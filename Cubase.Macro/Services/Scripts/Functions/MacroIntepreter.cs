using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Scripts.Parameters;
using Microsoft.Extensions.Logging;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Cubase.Macro.Services.Scripts.Functions
{
    // Runtime closure representing a parsed LambdaExpression: item => item.Name == "Audio"
    public sealed class ScriptLambda
    {
        public string ParameterName { get; }
        public Expression Body { get; }

        public ScriptLambda(string parameterName, Expression body)
        {
            ParameterName = parameterName;
            Body = body;
        }
    }

    /// <summary>
    /// Runtime instance of a class declared in the macro language.
    /// Properties are stored case-insensitively and remain available to JSON
    /// serializers through the Properties dictionary.
    /// </summary>
    public sealed class ScriptObject
    {
        public string ClassName { get; set; } = string.Empty;

        public Dictionary<string, object?> Properties { get; set; } =
            new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        // Parameterless constructor also allows System.Text.Json to
        // reconstruct the object when loading a saved instance.
        public ScriptObject()
        {
        }

        public ScriptObject(string className)
        {
            ClassName = className;
        }

        public bool TryGetProperty(string name, out object? value)
        {
            return Properties.TryGetValue(name, out value);
        }

        public void SetProperty(string name, object? value)
        {
            Properties[name] = value;
        }

        public override string ToString()
        {
            return $"{ClassName} object";
        }
    }

    /// <summary>
    /// Runtime instance of a generic list declared in the macro language,
    /// e.g. new List&lt;someclass&gt;().
    /// </summary>
    public sealed class ScriptList : List<object?>
    {
        public string ElementTypeName { get; set; } = string.Empty;

        public ScriptList()
        {
        }

        public ScriptList(string elementTypeName)
        {
            ElementTypeName = elementTypeName;
        }

        public override string ToString()
        {
            return $"List<{ElementTypeName}> ({Count} items)";
        }
    }

    public class MacroIntepreter : IMacroIntepreter
    {
        private const int MaxLoopIterations = 100_000;

        private LexVariableCollection variables = new LexVariableCollection();

        private IScriptFunctionService functionService;

        private readonly IScriptParameterService scriptParameterService;

        private readonly Dictionary<string, FunctionDeclaration> userFunctions =
            new Dictionary<string, FunctionDeclaration>(
                StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, ClassDeclaration> userClasses =
            new Dictionary<string, ClassDeclaration>(
                StringComparer.OrdinalIgnoreCase);

        private Action<string> OnError;
        private Action<string> OnProgress;

        private bool exitRequested = false;

        private int temporaryVariableCounter = 0;

        private ILogger<MacroIntepreter> log;

        private string scriptName = string.Empty;

        public List<string> DebugLog { get; private set; } = [];

        public List<string> ScriptLog { get; private set; } = [];

        public MacroIntepreter(IScriptFunctionService functionService,
                               ILogger<MacroIntepreter> logger,
                               IScriptParameterService scriptParameterService)
        {
            this.functionService = functionService;
            this.log = logger;
            this.scriptParameterService = scriptParameterService;
        }

        // ==========================================
        // EXECUTE SCRIPT
        // ==========================================

        public bool ProcessStatements(
            List<Statement> statements,
            Action<string> onError,
            Action<string> onProgress,
            ScriptInfo? scriptInfo)
        {
            this.DebugLog = new List<string>();
            this.ScriptLog = new List<string>();
            this.exitRequested = false;
            this.temporaryVariableCounter = 0;

            this.scriptName = scriptInfo?.Name ?? "Unnamed Script";

            var success = true;

            this.variables = new LexVariableCollection();

            this.userFunctions.Clear();
            this.userClasses.Clear();

            // Register classes before executing the script so instances can
            // be created before their class declaration appears in the file.
            RegisterClasses(statements);

            // populate any variables that were passed in via the scriptInfo
            if (scriptInfo?.Parameters != null)
            {
                this.scriptParameterService.AddFromMetaData(scriptInfo);
            }

            this.OnError = err =>
            {
                success = false;
                onError.Invoke(err);
            };

            this.OnProgress = onProgress;

            // Register all user-defined functions first.
            // This allows a function to be called before its declaration.
            RegisterFunctions(statements);

            // Execute the main script, skipping declarations which have
            // already been registered.
            var mainStatements = statements
                .Where(s => s is not FunctionDeclaration &&
                            s is not ClassDeclaration)
                .ToList();

            ProcessStatementList(mainStatements);

            OnProgress("Script Complete.");

            return success;
        }

        // ==========================================
        // REGISTER USER FUNCTIONS
        // ==========================================

        private void RegisterClasses(List<Statement> statements)
        {
            foreach (var statement in statements)
            {
                if (statement is not ClassDeclaration classDeclaration)
                    continue;

                if (userClasses.ContainsKey(classDeclaration.Name))
                {
                    OnError($"Class '{classDeclaration.Name}' has already been declared.");
                    continue;
                }

                Log($"Registering class '{classDeclaration.Name}'");
                userClasses.Add(classDeclaration.Name, classDeclaration);
            }
        }

        private void RegisterFunctions(List<Statement> statements)
        {
            foreach (var statement in statements)
            {
                if (statement is not FunctionDeclaration function)
                    continue;

                if (userFunctions.ContainsKey(function.Name))
                {
                    OnError($"Function '{function.Name}' has already been declared.");
                    continue;
                }
                Log($"Registering function '{function.Name}'");
                userFunctions.Add(function.Name, function);
            }
        }

        // ==========================================
        // VARIABLES
        // ==========================================

        private void ProcessVariable(VariableDeclaration variable)
        {
            var existingVariable = variables.GetVariableByName(variable.Name)
                                   ?? variables.AddVariable(variable.Name);

            EvaluateAndAssign(variable.Value, existingVariable);
        }

        private void ProcessAssignment(AssignmentStatement assignment)
        {
            // Newer parser versions populate Target for both ordinary
            // variable assignments and member assignments.
            if (assignment.Target is VariableExpression variableTarget)
            {
                var variable = variables.GetVariableByName(variableTarget.Name)
                               ?? variables.AddVariable(variableTarget.Name);

                EvaluateAndAssign(assignment.Value, variable);
                return;
            }

            if (assignment.Target is MemberAccessExpression memberTarget)
            {
                object? instance = EvaluateExpression(memberTarget.Target);
                object? value = EvaluateExpression(assignment.Value);

                if (instance == null)
                {
                    OnError(
                        $"Cannot assign property '{memberTarget.MemberName}' on a null object.");
                    return;
                }

                SetMemberValue(instance, memberTarget.MemberName, value);
                return;
            }

            // Backwards compatibility with AST assignments created by the
            // previous parser, where Target was not populated.
            if (assignment.Target == null &&
                !string.IsNullOrWhiteSpace(assignment.Name))
            {
                var existingVar = variables.GetVariableByName(assignment.Name)
                                  ?? variables.AddVariable(assignment.Name);

                EvaluateAndAssign(assignment.Value, existingVar);
                return;
            }

            OnError("The left-hand side of an assignment must be a variable or property.");
        }

        private void SetMemberValue(
            object target,
            string memberName,
            object? value)
        {
            if (target is ScriptObject scriptObject)
            {
                if (!scriptObject.Properties.ContainsKey(memberName))
                {
                    OnError(
                        $"Class '{scriptObject.ClassName}' does not contain property '{memberName}'.");
                    return;
                }

                var declaration = userClasses.TryGetValue(
                    scriptObject.ClassName,
                    out var classDefinition)
                    ? classDefinition.Properties.FirstOrDefault(
                        p => p.Name.Equals(memberName, StringComparison.OrdinalIgnoreCase))
                    : null;

                if (declaration != null && !IsValidPropertyValue(declaration, value))
                {
                    OnError(
                        $"Value assigned to '{scriptObject.ClassName}.{memberName}' " +
                        $"is not compatible with declared type '{declaration.CustomTypeName ?? declaration.Type.ToString()}'.");
                    return;
                }

                scriptObject.SetProperty(memberName, value);
                Log($"Set {scriptObject.ClassName}.{memberName} = {value ?? "<null>"}");
                return;
            }

            // Support System.Text.Json JsonObject.
            if (target is JsonObject jsonObject)
            {
                JsonNode? jsonValue;

                if (value is JsonNode existingNode)
                {
                    // JsonNode instances cannot have multiple parents.
                    jsonValue = existingNode.Parent != null
                        ? existingNode.DeepClone()
                        : existingNode;
                }
                else
                {
                    jsonValue = JsonSerializer.SerializeToNode(value);
                }

                jsonObject[memberName] = jsonValue;

                Log($"JSON member assigned: {memberName} = {value ?? "<null>"}");

                return;
            }

            if (target is IDictionary dictionary)
            {
                dictionary[memberName] = value;
                return;
            }

            Type type = target.GetType();

            var property = type.GetProperty(
                memberName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property != null)
            {
                if (!property.CanWrite)
                {
                    OnError($"Property '{memberName}' on '{type.Name}' is not writable.");
                    return;
                }

                try
                {
                    property.SetValue(target, ConvertForMember(value, property.PropertyType));
                    return;
                }
                catch (Exception ex)
                {
                    OnError(
                        $"Could not assign property '{memberName}' on '{type.Name}': {ex.GetBaseException().Message}");
                    return;
                }
            }

            var field = type.GetField(
                memberName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (field != null)
            {
                try
                {
                    field.SetValue(target, ConvertForMember(value, field.FieldType));
                    return;
                }
                catch (Exception ex)
                {
                    OnError(
                        $"Could not assign field '{memberName}' on '{type.Name}': {ex.GetBaseException().Message}");
                    return;
                }
            }

            OnError($"Member '{memberName}' was not found on type '{type.Name}'.");
        }

        private bool IsValidPropertyValue(
            PropertyDeclaration declaration,
            object? value)
        {
            if (value == null)
                return true;

            if (!string.IsNullOrWhiteSpace(declaration.CustomTypeName))
            {
                return value is ScriptObject scriptObject &&
                       scriptObject.ClassName.Equals(
                           declaration.CustomTypeName,
                           StringComparison.OrdinalIgnoreCase);
            }

            return declaration.Type switch
            {
                ScriptType.Any => true,
                ScriptType.String => value is string,
                ScriptType.Number => IsNumeric(value),
                ScriptType.Boolean => value is bool,
                ScriptType.Object => value is ScriptObject || value is IDictionary,
                ScriptType.List => value is IEnumerable && value is not string &&
                    (string.IsNullOrWhiteSpace(declaration.ElementTypeName) ||
                     (value is ScriptList scriptList &&
                      scriptList.ElementTypeName.Equals(
                          declaration.ElementTypeName,
                          StringComparison.OrdinalIgnoreCase))),
                _ => true
            };
        }

        private bool IsValidListElementType(string elementTypeName)
        {
            return elementTypeName.ToLowerInvariant() is
                       "any" or "string" or "number" or "int" or "double" or
                       "bool" or "boolean" or "object"
                   || userClasses.ContainsKey(elementTypeName);
        }

        private bool IsValidValueForTypeName(string typeName, object? value)
        {
            if (value == null)
                return true;

            return typeName.ToLowerInvariant() switch
            {
                "any" => true,
                "string" => value is string,
                "number" or "int" or "double" => IsNumeric(value),
                "bool" or "boolean" => value is bool,
                "object" => value is ScriptObject || value is IDictionary,
                _ => value is ScriptObject scriptObject &&
                     scriptObject.ClassName.Equals(typeName, StringComparison.OrdinalIgnoreCase)
            };
        }

        private static object? ConvertForMember(object? value, Type targetType)
        {
            if (value == null)
                return null;

            Type actualTargetType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (actualTargetType.IsInstanceOfType(value))
                return value;

            if (actualTargetType.IsEnum)
                return Enum.Parse(actualTargetType, Convert.ToString(value, CultureInfo.InvariantCulture)!, true);

            return Convert.ChangeType(value, actualTargetType, CultureInfo.InvariantCulture);
        }

        private void EvaluateAndAssign(
            Expression? valueExpr,
            LexVariable targetVariable)
        {
            var value = EvaluateExpression(valueExpr, targetVariable);

            targetVariable.Value = value;
            targetVariable.ValueType = value?.GetType().ToString()
                                       ?? typeof(object).ToString();

            Log($"Variable '{targetVariable.Name}' assigned value: " +
                $"{value ?? "<null>"} " +
                $"Type: {targetVariable.ValueType}");
        }

        // ==========================================
        // STATEMENT EXECUTION
        // ==========================================
        private ExecutionResult ProcessStatementList(List<Statement> statements)
        {
            var result = new ExecutionResult();

            if (exitRequested)
            {
                Log("Exit requested, stopping execution of statement list.");
                result.ShouldExit = true;
                return result;
            }

            foreach (var statement in statements)
            {
                switch (statement)
                {
                    case ExitStatement:
                        exitRequested = true;
                        result.ShouldExit = true;
                        return result;

                    case ReturnStatement returnStatement:
                        result.ShouldReturn = true;
                        result.ReturnValue = EvaluateExpression(returnStatement.Value);
                        Log($"Return statement executed with value: {result.ReturnValue}");
                        return result;

                    case FunctionDeclaration:
                    case ClassDeclaration:
                        // Declarations are registered before main execution.
                        break;

                    case VariableDeclaration varDecl:
                        ProcessVariable(varDecl);
                        break;

                    case AssignmentStatement assignStmt:
                        ProcessAssignment(assignStmt);
                        break;

                    case ExpressionStatement expressionStatement:
                        EvaluateExpression(expressionStatement.Expression);
                        break;

                    case IfStatement ifStatement:
                        result = ProcessIfStatement(ifStatement);

                        if (result.ShouldReturn || result.ShouldExit)
                            return result;

                        break;

                    case WhileStatement whileStatement:
                        result = ProcessWhileStatement(whileStatement);

                        if (result.ShouldReturn || result.ShouldExit)
                            return result;

                        break;

                    case ForEachStatement forEachStatement:
                        result = ProcessForEachStatement(forEachStatement);

                        if (result.ShouldReturn || result.ShouldExit)
                            return result;

                        break;

                    case null:
                        OnError("Statement is null in macro");
                        break;

                    default:
                        OnError($"Unsupported statement: {statement.GetType().Name}");
                        break;
                }

                if (exitRequested)
                {
                    result.ShouldExit = true;
                    return result;
                }
            }

            return result;
        }

        // ==========================================
        // IF STATEMENT
        // ==========================================

        private ExecutionResult ProcessIfStatement(IfStatement ifStatement)
        {
            Log($"Evaluating IF statement with condition: {ifStatement.Condition}");
            bool shouldContinue = EvaluateCondition(ifStatement.Condition);

            if (shouldContinue)
                return ProcessStatementList(ifStatement.ThenStatements);

            return ProcessStatementList(ifStatement.ElseStatements);
        }

        // ==========================================
        // WHILE STATEMENT
        // ==========================================

        private ExecutionResult ProcessWhileStatement(WhileStatement whileStatement)
        {
            int iterations = 0;

            while (EvaluateCondition(whileStatement.Condition))
            {
                if (++iterations > MaxLoopIterations)
                {
                    OnError(
                        $"While loop exceeded maximum iteration limit ({MaxLoopIterations}).");

                    break;
                }

                if (whileStatement.BodyStatements.Count < 1)
                {
                    OnError(
                        "While loop has no body statements to execute.");
                    break;
                }

                var result = ProcessStatementList(whileStatement.BodyStatements);

                if (result.ShouldReturn || result.ShouldExit)
                    return result;
            }

            return new ExecutionResult();
        }

        // ==========================================
        // FOREACH STATEMENT
        // ==========================================

        private ExecutionResult ProcessForEachStatement(
            ForEachStatement forEachStatement)
        {
            object? collection = EvaluateExpression(
                forEachStatement.Collection);

            if (collection == null)
            {
                OnError(
                    $"Foreach collection for '{forEachStatement.VariableName}' is null.");

                return new ExecutionResult();
            }

            if (collection is not IEnumerable enumerable || collection is string)
            {
                OnError(
                    $"Foreach expression must be a collection. " +
                    $"Received '{collection.GetType().Name}'.");

                return new ExecutionResult();
            }

            Log($"Starting foreach loop for '{forEachStatement.VariableName}'");

            // Create the loop variable, or reuse it if already declared.
            var loopVariable = variables.GetVariableByName(
                forEachStatement.VariableName)
                ?? variables.AddVariable(forEachStatement.VariableName);

            int iterations = 0;

            foreach (var item in enumerable)
            {
                if (++iterations > MaxLoopIterations)
                {
                    OnError(
                        $"Foreach loop exceeded maximum iteration limit ({MaxLoopIterations}).");

                    break;
                }

                // Assign the current collection item.
                loopVariable.Value = item;
                loopVariable.ValueType = item?.GetType().ToString()
                                         ?? typeof(object).ToString();

                Log(
                    $"Foreach '{forEachStatement.VariableName}' = {item}");

                // Execute the loop body.
                var result = ProcessStatementList(
                    forEachStatement.BodyStatements);

                // Propagate return and exit through the loop.
                if (result.ShouldReturn || result.ShouldExit)
                    return result;
            }

            Log(
                $"Finished foreach loop for '{forEachStatement.VariableName}'");

            return new ExecutionResult();
        }

        // ==========================================
        // EXPRESSIONS
        // ==========================================

        private object? EvaluateExpression(
            Expression? expression,
            LexVariable? targetVariable = null)
        {
            return expression switch
            {
                LiteralExpression literal =>
                    literal.Value,

                VariableExpression variable =>
                    ProcessVariableExpression(variable),

                FunctionCallExpression functionCall =>
                    ProcessFunctionCallExpression(
                        functionCall,
                        targetVariable),

                BinaryExpression binary =>
                    ProcessBinaryExpression(binary),

                UnaryExpression unary =>
                    ProcessUnaryExpression(unary),

                MemberAccessExpression memberAccess =>
                    ProcessMemberAccessExpression(memberAccess),

                NewExpression newExpression =>
                    ProcessNewExpression(newExpression),

                LambdaExpression lambda =>
                    new ScriptLambda(lambda.ParameterName, lambda.Body),

                CollectionMethodCallExpression methodCall =>
                    ProcessCollectionMethodCallExpression(methodCall),

                _ => null
            };
        }

        // ==========================================
        // CLASS & GENERIC LIST INSTANCE CREATION
        // ==========================================

        private object? ProcessNewExpression(NewExpression expression)
        {
            if (expression.ClassName.Equals("List", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(expression.GenericTypeArgument))
                {
                    OnError("List requires a generic type argument, e.g. new List<someclass>().");
                    return null;
                }

                if (expression.Arguments.Count > 0)
                {
                    OnError($"List<{expression.GenericTypeArgument}> does not accept constructor arguments.");
                    return null;
                }

                if (!IsValidListElementType(expression.GenericTypeArgument))
                {
                    OnError($"List element type '{expression.GenericTypeArgument}' is not a valid type or declared class.");
                    return null;
                }

                Log($"Created instance of List<{expression.GenericTypeArgument}>");
                return new ScriptList(expression.GenericTypeArgument);
            }

            if (!userClasses.TryGetValue(expression.ClassName, out var declaration))
            {
                OnError($"Class '{expression.ClassName}' has not been declared.");
                return null;
            }

            if (expression.Arguments.Count > 0)
            {
                OnError(
                    $"Class '{expression.ClassName}' does not define a constructor. " +
                    "Use an empty argument list: new " + expression.ClassName + "().");
                return null;
            }

            var instance = new ScriptObject(declaration.Name);

            // Create every declared property first. This means an unset
            // property is still known to the runtime and can be assigned.
            foreach (var property in declaration.Properties)
                instance.SetProperty(property.Name, null);

            // Apply declared defaults after all property names exist.
            foreach (var property in declaration.Properties)
            {
                if (property.DefaultValue == null)
                    continue;

                object? defaultValue = EvaluateExpression(property.DefaultValue);

                if (!IsValidPropertyValue(property, defaultValue))
                {
                    OnError(
                        $"Default value for '{declaration.Name}.{property.Name}' " +
                        $"is not compatible with declared type '{property.CustomTypeName ?? property.Type.ToString()}'.");
                    continue;
                }

                instance.SetProperty(property.Name, defaultValue);
            }

            Log($"Created instance of class '{declaration.Name}'");
            return instance;
        }

        // ==========================================
        // LAMBDA & COLLECTION METHODS
        // ==========================================

        private object? InvokeLambda(ScriptLambda lambda, object? item)
        {
            var existing = variables.GetVariableByName(lambda.ParameterName);
            bool existedBefore = existing != null;
            object? previousValue = existing?.Value;
            string previousType = existing?.ValueType ?? typeof(object).ToString();

            var paramVar = existing ?? variables.AddVariable(lambda.ParameterName);
            paramVar.Value = item;
            paramVar.ValueType = item?.GetType().ToString() ?? typeof(object).ToString();

            try
            {
                return EvaluateExpression(lambda.Body);
            }
            finally
            {
                if (existedBefore)
                {
                    paramVar.Value = previousValue;
                    paramVar.ValueType = previousType;
                }
                else
                {
                    paramVar.Value = null;
                    paramVar.ValueType = typeof(object).ToString();
                }
            }
        }

        private ScriptLambda? TryGetLambdaArgument(
            CollectionMethodCallExpression call,
            int index,
            string methodName)
        {
            if (call.Arguments.Count <= index)
            {
                OnError($"Method '{methodName}' requires a lambda argument.");
                return null;
            }

            object? argValue = EvaluateExpression(call.Arguments[index]);
            if (argValue is ScriptLambda lambda)
                return lambda;

            OnError($"Argument {index + 1} of '{methodName}' must be a lambda expression.");
            return null;
        }

        private object? ProcessCollectionMethodCallExpression(
            CollectionMethodCallExpression call)
        {
            object? target = EvaluateExpression(call.Target);

            if (target == null)
            {
                OnError($"Cannot call '.{call.MethodName}(...)' on a null collection.");
                return null;
            }

            string method = call.MethodName.ToLowerInvariant();

            if (target is ScriptList scriptList)
            {
                switch (method)
                {
                    case "add":
                        {
                            if (call.Arguments.Count != 1)
                            {
                                OnError($"Method 'add' expects 1 argument, received {call.Arguments.Count}.");
                                return null;
                            }

                            object? item = EvaluateExpression(call.Arguments[0]);
                            if (!IsValidValueForTypeName(scriptList.ElementTypeName, item))
                            {
                                OnError(
                                    $"Cannot add '{item?.GetType().Name ?? "null"}' to List<{scriptList.ElementTypeName}>.");
                                return null;
                            }

                            scriptList.Add(item);
                            Log($"Added item to List<{scriptList.ElementTypeName}> (Count: {scriptList.Count}).");
                            return null;
                        }

                    case "remove":
                        {
                            if (call.Arguments.Count != 1)
                            {
                                OnError($"Method 'remove' expects 1 argument, received {call.Arguments.Count}.");
                                return null;
                            }

                            object? item = EvaluateExpression(call.Arguments[0]);
                            return scriptList.Remove(item);
                        }

                    case "clear":
                        {
                            scriptList.Clear();
                            return null;
                        }
                }
            }

            if (target is not IEnumerable enumerable || target is string)
            {
                OnError(
                    $"Target of '.{call.MethodName}(...)' must be a collection. " +
                    $"Received '{target.GetType().Name}'.");
                return null;
            }

            var items = enumerable.Cast<object?>().ToList();

            switch (method)
            {
                case "where":
                    {
                        var predicate = TryGetLambdaArgument(call, 0, "Where");
                        if (predicate == null) return null;

                        var result = new List<object?>();
                        foreach (var item in items)
                        {
                            if (IsTruthy(InvokeLambda(predicate, item)))
                                result.Add(item);
                        }

                        Log($"Where() matched {result.Count} of {items.Count} items.");
                        return result;
                    }

                case "select":
                    {
                        var selector = TryGetLambdaArgument(call, 0, "Select");
                        if (selector == null) return null;

                        var result = new List<object?>();
                        foreach (var item in items)
                        {
                            result.Add(InvokeLambda(selector, item));
                        }

                        Log($"Select() projected {result.Count} items.");
                        return result;
                    }

                case "firstordefault":
                    {
                        if (call.Arguments.Count == 0)
                            return items.FirstOrDefault();

                        var predicate = TryGetLambdaArgument(call, 0, "FirstOrDefault");
                        if (predicate == null) return null;

                        foreach (var item in items)
                        {
                            if (IsTruthy(InvokeLambda(predicate, item)))
                                return item;
                        }

                        return null;
                    }

                case "any":
                    {
                        if (call.Arguments.Count == 0)
                            return items.Count > 0;

                        var predicate = TryGetLambdaArgument(call, 0, "Any");
                        if (predicate == null) return false;

                        foreach (var item in items)
                        {
                            if (IsTruthy(InvokeLambda(predicate, item)))
                                return true;
                        }

                        return false;
                    }

                case "all":
                    {
                        var predicate = TryGetLambdaArgument(call, 0, "All");
                        if (predicate == null) return false;

                        foreach (var item in items)
                        {
                            if (!IsTruthy(InvokeLambda(predicate, item)))
                                return false;
                        }

                        return true;
                    }

                case "count":
                    {
                        if (call.Arguments.Count == 0)
                            return (double)items.Count;

                        var predicate = TryGetLambdaArgument(call, 0, "Count");
                        if (predicate == null) return (double)0;

                        int count = 0;
                        foreach (var item in items)
                        {
                            if (IsTruthy(InvokeLambda(predicate, item)))
                                count++;
                        }

                        return (double)count;
                    }

                default:
                    OnError($"Unsupported collection method '{call.MethodName}'.");
                    return null;
            }
        }

        // ==========================================
        // FUNCTION CALLS
        // ==========================================

        private FunctionCallExpression MaterializeArguments(FunctionCallExpression call)
        {
            var resolvedArgs = new List<Expression>(call.Arguments.Count);

            foreach (var arg in call.Arguments)
            {
                if (arg is LiteralExpression || arg is VariableExpression)
                {
                    resolvedArgs.Add(arg);
                    continue;
                }

                object? evaluated = EvaluateExpression(arg);
                resolvedArgs.Add(new LiteralExpression { Value = evaluated });
            }

            return new FunctionCallExpression
            {
                Name = call.Name,
                Arguments = resolvedArgs
            };
        }

        private object? ProcessFunctionCallExpression(
            FunctionCallExpression functionCall,
            LexVariable? targetVariable = null)
        {
            // Is this one of our own functions?
            if (userFunctions.TryGetValue(
                    functionCall.Name,
                    out var userFunction))
            {
                object? returnValue = ExecuteUserFunction(
                    userFunction,
                    functionCall);

                if (targetVariable != null)
                    targetVariable.Value = returnValue;
                Log($"Executing user-defined function '{functionCall.Name}' which returned {returnValue}");
                return returnValue;
            }

            Log($"Executing FunctionService Function '{functionCall.Name}' with variable Name:{targetVariable?.Name} Value:{targetVariable?.Value} Type:{targetVariable?.ValueType} ");

            var materializedCall = MaterializeArguments(functionCall);

            // Otherwise execute a built-in Cubase function.
            var result = functionService.ExecuteFunction(
                materializedCall,
                OnError,
                OnProgress,
                variables,
                targetVariable,
                ScriptLog);

            if (targetVariable != null)
                targetVariable.Value = result;

            return result;
        }

        // ==========================================
        // USER-DEFINED FUNCTION EXECUTION
        // ==========================================
        private object? ExecuteUserFunction(
            FunctionDeclaration function,
            FunctionCallExpression functionCall)
        {
            Log($"Executing user-defined function '{function.Name}'");

            // Adjust `function.Parameters` if your AST property has a different name
            var parameters = function.Parameters ?? [];

            if (functionCall.Arguments.Count != parameters.Count)
            {
                OnError(
                    $"Function '{function.Name}' expects {parameters.Count} " +
                    $"argument(s), but received {functionCall.Arguments.Count}.");
                return null;
            }

            // 1. Evaluate all arguments in the caller's scope before shadowing anything.
            var evaluatedArgs = new object?[parameters.Count];
            for (int i = 0; i < parameters.Count; i++)
            {
                evaluatedArgs[i] = EvaluateExpression(functionCall.Arguments[i]);
            }

            // 2. Bind parameters into `variables` (so outer variables remain accessible)
            //    while recording prior state so parameter scope cleans up afterward.
            var savedBindings = new List<(
                LexVariable Variable,
                bool ExistedBefore,
                object? PreviousValue,
                string PreviousType)>(parameters.Count);

            for (int i = 0; i < parameters.Count; i++)
            {
                string paramName = parameters[i];
                object? argValue = evaluatedArgs[i];

                var existing = variables.GetVariableByName(paramName);
                bool existedBefore = existing != null;
                object? previousValue = existing?.Value;
                string previousType = existing?.ValueType ?? typeof(object).ToString();

                var paramVar = existing ?? variables.AddVariable(paramName);
                paramVar.Value = argValue;
                paramVar.ValueType = argValue?.GetType().ToString()
                                     ?? typeof(object).ToString();

                savedBindings.Add((paramVar, existedBefore, previousValue, previousType));
            }

            try
            {
                // Outer/main-scope variables are still in `variables` and accessible here.
                var result = ProcessStatementList(function.BodyStatements);
                return result.ReturnValue;
            }
            finally
            {
                // Restore shadowed outer variables, or clear parameter-only variables.
                for (int i = savedBindings.Count - 1; i >= 0; i--)
                {
                    var binding = savedBindings[i];
                    if (binding.ExistedBefore)
                    {
                        binding.Variable.Value = binding.PreviousValue;
                        binding.Variable.ValueType = binding.PreviousType;
                    }
                    else
                    {
                        binding.Variable.Value = null;
                        binding.Variable.ValueType = typeof(object).ToString();
                    }
                }
            }
        }

        // ==========================================
        // CONDITIONS
        // ==========================================

        private bool EvaluateCondition(Expression? condition)
        {
            var result = EvaluateExpression(condition);
            var truthy = IsTruthy(result);
            Log($"Evaluating condition: {condition} => {truthy}");
            return truthy;
        }

        private static bool IsTruthy(object? value)
        {
            return value switch
            {
                null => false,
                bool b => b,
                double d => d != 0,
                float f => f != 0,
                int i => i != 0,
                long l => l != 0,
                string s => !string.IsNullOrEmpty(s),
                _ => true
            };
        }

        // ==========================================
        // MEMBER ACCESS
        // ==========================================

        private object? ProcessMemberAccessExpression(
            MemberAccessExpression expression)
        {
            // First evaluate the object on the left.
            object? target = EvaluateExpression(expression.Target);

            if (target == null)
            {
                OnError(
                    $"Cannot access member '{expression.MemberName}' on a null object.");

                return null;
            }

            Type type = target.GetType();

            // Support instances of classes declared in the macro script.
            if (target is ScriptObject scriptObject)
            {
                if (scriptObject.TryGetProperty(expression.MemberName, out var scriptValue))
                {
                    Log($"Member access: {scriptObject.ClassName}.{expression.MemberName} = {scriptValue ?? "<null>"}");
                    return scriptValue;
                }

                OnError(
                    $"Class '{scriptObject.ClassName}' does not contain property '{expression.MemberName}'.");
                return null;
            }

            // Support System.Text.Json JsonObject.
            if (target is JsonObject jsonObject)
            {
                if (jsonObject.TryGetPropertyValue(
                    expression.MemberName,
                    out JsonNode? jsonValue))
                {
                    object? value = UnwrapJsonValue(jsonValue);

                    Log($"JSON member access: {expression.MemberName} = {value ?? "<null>"}");

                    return value;
                }

                OnError(
                    $"JSON object does not contain property '{expression.MemberName}'.");

                return null;
            }

            // Support dictionaries.
            if (target is IDictionary dictionary)
            {
                if (dictionary.Contains(expression.MemberName))
                    return dictionary[expression.MemberName];

                OnError(
                    $"Dictionary does not contain key '{expression.MemberName}'.");

                return null;
            }

            // Look for a public instance property.
            var property = type.GetProperty(
                expression.MemberName,
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.IgnoreCase);

            if (property != null)
            {
                if (!property.CanRead)
                {
                    OnError($"Property '{expression.MemberName}' is not readable.");
                    return null;
                }

                var value = property.GetValue(target);
                Log($"Member access: {type.Name}.{property.Name} = {value ?? "<null>"}");
                return value;
            }

            // Look for a public instance field.
            var field = type.GetField(
                expression.MemberName,
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.IgnoreCase);

            if (field != null)
                return field.GetValue(target);

            OnError(
                $"Member '{expression.MemberName}' was not found on type '{type.Name}'.");

            return null;
        }

        // ==========================================
        // BINARY EXPRESSIONS
        // ==========================================

        private object? UnwrapJsonValue(JsonNode? node)
        {
            if (node == null)
                return null;

            if (node is JsonObject || node is JsonArray)
                return node;

            JsonValue value = node.AsValue();

            if (value.TryGetValue<string>(out var text))
                return text;

            if (value.TryGetValue<bool>(out var boolean))
                return boolean;

            if (value.TryGetValue<long>(out var integer))
                return integer;

            if (value.TryGetValue<double>(out var number))
                return number;

            if (value.TryGetValue<decimal>(out var decimalNumber))
                return decimalNumber;

            return node.ToJsonString();
        }

        private object? ProcessBinaryExpression(BinaryExpression binaryExpression)
        {
            Log($"Evaluating binary expression: {binaryExpression.Left} {binaryExpression.Operator} {binaryExpression.Right}");

            string op = binaryExpression.Operator.ToLowerInvariant();

            // Logical AND (short circuit)
            if (op == "&&" || op == "and")
            {
                return EvaluateCondition(binaryExpression.Left) &&
                       EvaluateCondition(binaryExpression.Right);
            }

            // Logical OR (short circuit)
            if (op == "||" || op == "or")
            {
                return EvaluateCondition(binaryExpression.Left) ||
                       EvaluateCondition(binaryExpression.Right);
            }

            object? left = EvaluateExpression(binaryExpression.Left);
            object? right = EvaluateExpression(binaryExpression.Right);

            switch (op)
            {
                // Arithmetic
                case "+":
                    if (left is string || right is string)
                        return $"{left}{right}";

                    return ConvertToDouble(left) + ConvertToDouble(right);

                case "-":
                    return ConvertToDouble(left) - ConvertToDouble(right);

                case "*":
                    return ConvertToDouble(left) * ConvertToDouble(right);

                case "/":
                    {
                        double divisor = ConvertToDouble(right);

                        if (divisor == 0)
                        {
                            OnError("Division by zero is not allowed.");
                            return null;
                        }

                        return ConvertToDouble(left) / divisor;
                    }

                case "%":
                    {
                        double divisor = ConvertToDouble(right);

                        if (divisor == 0)
                        {
                            OnError("Division by zero is not allowed.");
                            return null;
                        }

                        return ConvertToDouble(left) % divisor;
                    }

                // Comparisons
                case "==":
                    return AreEqual(left, right);

                case "!=":
                    return !AreEqual(left, right);

                case ">":
                    return ConvertToDouble(left) > ConvertToDouble(right);

                case "<":
                    return ConvertToDouble(left) < ConvertToDouble(right);

                case "<=":
                    return ConvertToDouble(left) <= ConvertToDouble(right);

                case ">=":
                    return ConvertToDouble(left) >= ConvertToDouble(right);

                default:
                    OnError($"Unsupported operator '{binaryExpression.Operator}'.");
                    return null;
            }
        }

        private bool AreEqual(object? left, object? right)
        {
            if (left == null || right == null)
                return left == right;

            if (IsNumeric(left) && IsNumeric(right))
            {
                return ConvertToDouble(left) == ConvertToDouble(right);
            }

            return Equals(left, right);
        }

        private static bool IsNumeric(object value)
        {
            return Type.GetTypeCode(value.GetType()) switch
            {
                TypeCode.Byte => true,
                TypeCode.SByte => true,
                TypeCode.Int16 => true,
                TypeCode.UInt16 => true,
                TypeCode.Int32 => true,
                TypeCode.UInt32 => true,
                TypeCode.Int64 => true,
                TypeCode.UInt64 => true,
                TypeCode.Single => true,
                TypeCode.Double => true,
                TypeCode.Decimal => true,
                _ => false
            };
        }

        private object? ProcessUnaryExpression(UnaryExpression expression)
        {
            var value = EvaluateExpression(expression.Operand);

            switch (expression.Operator.ToLowerInvariant())
            {
                case "!":
                case "not":
                    return !IsTruthy(value);

                default:
                    OnError($"Unsupported unary operator '{expression.Operator}'.");
                    return null;
            }
        }

        private double ConvertToDouble(object? value)
        {
            if (value == null)
                throw new InvalidOperationException(
                    "Cannot compare a null value numerically.");

            try
            {
                return Convert.ToDouble(
                    value,
                    CultureInfo.InvariantCulture);
            }
            catch
            {
                OnError(
                    $"Cannot convert '{value}' to a number for comparison.");

                return 0;
            }
        }

        // ==========================================
        // VARIABLE LOOKUP
        // ==========================================

        private object? ProcessVariableExpression(
            VariableExpression variableExpression)
        {
            var lexVar = variables.GetVariableByName(
                variableExpression.Name);

            if (lexVar == null)
            {
                OnError(
                    $"Variable '{variableExpression.Name}' has not been declared.");

                return null;
            }
            Log($"Processing variable expression: {variableExpression.Name} {lexVar.Value}");
            return lexVar.Value;
        }

        // ==========================================
        // LOGGING
        // ==========================================

        private void Log(string message)
        {
            log.LogInformation($"[{scriptName}] {message}");
            this.DebugLog.Add($"{DateTime.Now.TimeOfDay.ToString()} {scriptName} {message}");
        }

        public void InitialiseSytaxChecking()
        {
            this.functionService = new MockFunctionService();
        }
    }
}
