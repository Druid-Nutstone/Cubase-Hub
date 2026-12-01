using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class MacroIntepreter : IMacroIntepreter
    {
        private const int MaxLoopIterations = 100_000;

        private LexVariableCollection variables = new LexVariableCollection();

        private readonly IScriptFunctionService functionService;

        private Action<string> OnError;

        private Action<string> OnProgress;

        public MacroIntepreter(IScriptFunctionService functionService)
        {
            this.functionService = functionService;
        }

        private bool exitRequested = false;

        public bool ProcessStatements(List<Statement> statements, Action<string> onError, Action<string> onProgress)
        {
            this.exitRequested = false;

            var success = true;

            this.functionService.ClearLogs();

            this.variables = new LexVariableCollection();

            this.OnError = (err) =>
            {
                success = false;
                onError.Invoke(err);
            };

            this.OnProgress = onProgress;

            this.ProcessStatementList(statements);
            OnProgress("Script Complete.");
            return success;
        }

        private void ProcessVariable(VariableDeclaration variable)
        {
            var newVariable = this.variables.AddVariable(variable.Name);
            EvaluateAndAssign(variable.Value, newVariable);
        }

        private void ProcessAssignment(AssignmentStatement assignment)
        {
            var existingVar = this.variables.GetVariableByName(assignment.Name)
                              ?? this.variables.AddVariable(assignment.Name);
            EvaluateAndAssign(assignment.Value, existingVar);
        }

        private void EvaluateAndAssign(Expression? valueExpr, LexVariable targetVariable)
        {
            switch (valueExpr)
            {
                case FunctionCallExpression fce:
                    this.ProcessFunctionCallExpression(fce, targetVariable);
                    break;
                case VariableExpression varExpr:
                    targetVariable.Value = ProcessVariableExpression(varExpr);
                    break;
                case LiteralExpression litExpr:
                    targetVariable.Value = litExpr.Value;
                    break;
            }
        }

        private void ProcessFunctionCallExpression(FunctionCallExpression functionCall, LexVariable? variable = null)
        {
            var result = this.functionService.ExecuteFunction(functionCall, this.OnError, this.OnProgress, variables, variable);
        }

        private void ProcessStatementList(List<Statement> statements)
        {
            if (this.exitRequested)
            {
                return;
            }

            foreach (var statement in statements)
            {
                switch (statement)
                {
                    case ExitStatement exit:
                        this.exitRequested = true;
                        return;
                    case VariableDeclaration varDecl:
                        ProcessVariable(varDecl);
                        break;
                    case AssignmentStatement assignStmt:
                        ProcessAssignment(assignStmt);
                        break;
                    case ExpressionStatement varExpr:
                        switch (varExpr.Expression)
                        {
                            case FunctionCallExpression varFCE:
                                ProcessFunctionCallExpression(varFCE);
                                break;
                        }
                        break;
                    case IfStatement varIf:
                        ProcessIfStatement(varIf);
                        break;
                    case WhileStatement varWhile:
                        ProcessWhileStatement(varWhile);
                        break;
                    case null:
                        this.OnError("Statement is null in macro");
                        break;
                    default:
                        this.OnError($"Unsupported statement: {statement.GetType().Name}");
                        break;
                }
            }
        }

        private void ProcessWhileStatement(WhileStatement whileStatement)
        {
            int iterations = 0;

            while (EvaluateCondition(whileStatement.Condition))
            {
                if (++iterations > MaxLoopIterations)
                {
                    this.OnError($"While loop exceeded maximum iteration limit ({MaxLoopIterations}).");
                    break;
                }

                this.ProcessStatementList(whileStatement.BodyStatements);

                if (this.exitRequested)
                {
                    break;
                }
            }
        }

        private bool EvaluateCondition(Expression? condition)
        {
            return condition switch
            {
                BinaryExpression binExpr => ProcessBinaryExpression(binExpr),
                VariableExpression varExpr => IsTruthy(ProcessVariableExpression(varExpr)),
                LiteralExpression litExpr => IsTruthy(litExpr.Value),
                _ => false
            };
        }

        private static bool IsTruthy(object? value)
        {
            return value switch
            {
                null => false,
                bool b => b,
                double d => d != 0,
                int i => i != 0,
                string s => !string.IsNullOrEmpty(s),
                _ => true
            };
        }

        private void ProcessIfStatement(IfStatement ifStatement)
        {
            bool shouldContinue = EvaluateCondition(ifStatement.Condition);
            if (shouldContinue)
            {
                this.ProcessStatementList(ifStatement.ThenStatements);
            }
            else
            {
                this.ProcessStatementList(ifStatement.ElseStatements);
            }
        }

        private bool ProcessBinaryExpression(BinaryExpression binaryExpression)
        {
            object? left = binaryExpression.Left switch
            {
                VariableExpression varExpr => ProcessVariableExpression(varExpr),
                LiteralExpression litExpr => litExpr.Value,
                _ => null
            };

            object? right = binaryExpression.Right switch
            {
                VariableExpression varExpr => ProcessVariableExpression(varExpr),
                LiteralExpression litExpr => litExpr.Value,
                _ => null
            };

            switch (binaryExpression.Operator)
            {
                case "==":
                    return Equals(left, right);

                case "!=":
                    return !Equals(left, right);
                case ">":
                    var leftNumgtr = (double)left;
                    var rightNumgtr = (double)right;
                    return leftNumgtr > rightNumgtr;
                case "<":
                    var leftNumlsn = (double)left;
                    var rightNumlsn = (double)right;
                    return leftNumlsn < rightNumlsn;
                case "<=":
                    var leftNumlsne = (double)left;
                    var rightNumlsne = (double)right;
                    return leftNumlsne <= rightNumlsne;
                case ">=":
                    var leftNumgte = (double)left;
                    var rightNumgte = (double)right;
                    return leftNumgte >= rightNumgte;
                default:
                    return false;
            }
        }

        private object? ProcessVariableExpression(VariableExpression variableExpression)
        {
            var lexVar = this.variables.GetVariableByName(variableExpression.Name);
            return lexVar?.Value;
        }

        public List<string> GetLogs()
        {
            return this.functionService.GetLog();
        }
    }
}