
using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Scripts.Parameters;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class MacroIntepreter : IMacroIntepreter
    {
        private const int MaxLoopIterations = 100_000;

        private LexVariableCollection variables = new LexVariableCollection();

        private readonly IScriptFunctionService functionService;

        private readonly IScriptParameterService scriptParameterService;

        private readonly Dictionary<string, FunctionDeclaration> userFunctions =
            new Dictionary<string, FunctionDeclaration>(
                StringComparer.OrdinalIgnoreCase);

        private Action<string> OnError;
        private Action<string> OnProgress;

        private bool exitRequested = false;

        private int temporaryVariableCounter = 0;

        private ILogger<MacroIntepreter> log;

        private string scriptName = string.Empty;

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
            this.exitRequested = false;
            this.temporaryVariableCounter = 0;

            this.scriptName = scriptInfo?.Name ?? "Unnamed Script";

            var success = true;

            this.variables = new LexVariableCollection();

            this.userFunctions.Clear();

            // populate any variables that were passed in via the scriptInfo
            if (scriptInfo?.Parameters != null)
            {
                this.scriptParameterService.AddFromMetaData(scriptInfo);
            }
            ;

            this.OnError = err =>
            {
                success = false;
                onError.Invoke(err);
            };

            this.OnProgress = onProgress;

            // Register all user-defined functions first.
            // This allows a function to be called before its declaration.
            RegisterFunctions(statements);

            // Execute the main script, skipping function declarations.
            var mainStatements = statements
                .Where(s => s is not FunctionDeclaration)
                .ToList();

            ProcessStatementList(mainStatements);

            OnProgress("Script Complete.");

            return success;
        }

        // ==========================================
        // REGISTER USER FUNCTIONS
        // ==========================================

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
            var existingVar = variables.GetVariableByName(assignment.Name)
                              ?? variables.AddVariable(assignment.Name);

            EvaluateAndAssign(assignment.Value, existingVar);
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

            if (collection is not System.Collections.IEnumerable enumerable)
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

                _ => null
            };
        }

        // ==========================================
        // FUNCTION CALLS
        // ==========================================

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
            // Otherwise execute a built-in Cubase function.
            var result = functionService.ExecuteFunction(
                functionCall,
                OnError,
                OnProgress,
                variables,
                targetVariable);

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
            // This implementation currently supports parameterless functions.
            if (functionCall.Arguments.Count > 0)
            {
                OnError(
                    $"Function '{function.Name}' does not accept arguments.");

                return null;
            }

            var result = ProcessStatementList(
                function.BodyStatements);

            return result.ReturnValue;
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

            // Support dictionaries.
            if (target is System.Collections.IDictionary dictionary)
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
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.IgnoreCase);

            if (property != null)
            {
                // remove this after testing !!!

                var value = property.GetValue(target);

                Log($"Member access: {type.Name}.{property.Name} = " +
                    $"{value ?? "<null>"}");

                if (property.CanRead)
                    return value;

                OnError($"Property '{expression.MemberName}' is not readable.");
                return null;

                // ADD THIS AFTER TESTING 
                //if (property.CanRead)
                //    return property.GetValue(target);

                //OnError(
                //    $"Property '{expression.MemberName}' is not readable.");

                //return null;
            }

            // Look for a public instance field.
            var field = type.GetField(
                expression.MemberName,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.IgnoreCase);

            if (field != null)
                return field.GetValue(target);

            OnError(
                $"Member '{expression.MemberName}' was not found on type '{type.Name}'.");

            return null;
        }
        // ==========================================
        // BINARY EXPRESSIONS
        // ==========================================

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

        //private bool ProcessBinaryExpression(BinaryExpression binaryExpression)
        //{
        //    Log($"Evaluating binary expression: {binaryExpression.Left} {binaryExpression.Operator} {binaryExpression.Right}");
        //    // Logical AND
        //    if (binaryExpression.Operator == "&&" ||
        //        binaryExpression.Operator.Equals(
        //            "and", StringComparison.OrdinalIgnoreCase))
        //    {
        //        return EvaluateCondition(binaryExpression.Left) &&
        //               EvaluateCondition(binaryExpression.Right);
        //    }

        //    // Logical OR
        //    if (binaryExpression.Operator == "||" ||
        //        binaryExpression.Operator.Equals(
        //            "or", StringComparison.OrdinalIgnoreCase))
        //    {
        //        return EvaluateCondition(binaryExpression.Left) ||
        //               EvaluateCondition(binaryExpression.Right);
        //    }

        //    object? left = EvaluateExpression(
        //        binaryExpression.Left);

        //    object? right = EvaluateExpression(
        //        binaryExpression.Right);

        //    switch (binaryExpression.Operator)
        //    {
        //        case "==":
        //            return Equals(left, right);

        //        case "!=":
        //            return !Equals(left, right);

        //        case ">":
        //            return ConvertToDouble(left) >
        //                   ConvertToDouble(right);

        //        case "<":
        //            return ConvertToDouble(left) <
        //                   ConvertToDouble(right);

        //        case "<=":
        //            return ConvertToDouble(left) <=
        //                   ConvertToDouble(right);

        //        case ">=":
        //            return ConvertToDouble(left) >=
        //                   ConvertToDouble(right);

        //        default:
        //            OnError(
        //                $"Unsupported operator '{binaryExpression.Operator}'.");

        //            return false;
        //    }
        //}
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
        }

    }
}
