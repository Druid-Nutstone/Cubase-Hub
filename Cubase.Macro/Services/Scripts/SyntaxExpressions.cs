namespace Cubase.Macro.Services.Scripts
{
    public abstract class Statement
    {
    }

    public abstract class Expression
    {
    }

    public class ExitStatement : Statement
    {
    }

    public class FunctionHelp
    {
        public string Summary { get; set; } = string.Empty;
        public string? Returns { get; set; }

        public Dictionary<string, string> Parameters { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }

    // var track = ...
    public class VariableDeclaration : Statement
    {
        public string Name { get; set; }
        public Expression Value { get; set; }
    }

    // track = ...
    public class AssignmentStatement : Statement
    {
        public string Name { get; set; }

        public Expression? Target { get; set; }

        public Expression Value { get; set; }
    }

    // if ... then ... else ... end if
    public class IfStatement : Statement
    {
        public Expression Condition { get; set; }

        public List<Statement> ThenStatements { get; set; } = new();

        public List<Statement> ElseStatements { get; set; } = new();
    }

    // Function call used as a statement
    public class ExpressionStatement : Statement
    {
        public Expression Expression { get; set; }
    }

    public class FunctionDeclaration : Statement
    {
        public string Name { get; set; }

        public List<string> Parameters { get; set; } = new();

        public List<Statement> BodyStatements { get; set; } = new();

        public FunctionHelp? Help { get; set; } = new();
    }

    public class ReturnStatement : Statement
    {
        public Expression? Value { get; set; }
    }

    public class WhileStatement : Statement
    {
        public Expression Condition { get; set; }

        public List<Statement> BodyStatements { get; set; } = new();
    }

    // Literal: "Vocal", 123, true, null
    public class LiteralExpression : Expression
    {
        public object Value { get; set; }
    }

    // Variable reference: track
    public class VariableExpression : Expression
    {
        public string Name { get; set; }
    }

    // Function call: selecttrack("Vocal")
    public class FunctionCallExpression : Expression
    {
        public string Name { get; set; }

        public List<Expression> Arguments { get; set; } = new();
    }

    // Comparison / arithmetic / logical expression
    public class BinaryExpression : Expression
    {
        public Expression Left { get; set; }

        public string Operator { get; set; }

        public Expression Right { get; set; }
    }

    // Unary expression: !value, not value
    public class UnaryExpression : Expression
    {
        public string Operator { get; set; }

        public Expression Operand { get; set; }
    }

    public class MacroFunction
    {
        public string Name { get; set; }

        public List<Statement> BodyStatements { get; set; } = new();
    }

    public class ExecutionResult
    {
        public bool ShouldReturn { get; set; }

        public bool ShouldExit { get; set; }

        public object? ReturnValue { get; set; }
    }

    public class ForEachStatement : Statement
    {
        public string VariableName { get; set; }

        public Expression Collection { get; set; }

        public List<Statement> BodyStatements { get; set; } = new();
    }

    // track.Type or track.MixerChannel.Volume
    public class MemberAccessExpression : Expression
    {
        public Expression Target { get; set; }

        public string MemberName { get; set; }
    }

    // track => track.TrackType == "Audio"
    public class LambdaExpression : Expression
    {
        public string ParameterName { get; set; }

        public Expression Body { get; set; }
    }

    // tracks.Where(...) or tracks.Select(...)
    public class CollectionMethodCallExpression : Expression
    {
        public Expression Target { get; set; }

        public string MethodName { get; set; }

        public List<Expression> Arguments { get; set; } = new();
    }

    // ============================================================
    // USER-DEFINED CLASSES AND OBJECTS
    // ============================================================

    public enum ScriptType
    {
        Any,
        String,
        Number,
        Boolean,
        Object,
        List
    }

    // class PluginPreset ... end class
    public class ClassDeclaration : Statement
    {
        public string Name { get; set; }

        public List<PropertyDeclaration> Properties { get; set; } = new();
    }

    // property Name as string
    // property Items as List<someclass>
    public class PropertyDeclaration
    {
        public string Name { get; set; }

        public ScriptType Type { get; set; } = ScriptType.Any;

        // Optional default value.
        // Example: property Enabled as boolean = true
        public Expression? DefaultValue { get; set; }

        // Used for custom class types, e.g. property EQ as EQSettings
        public string? CustomTypeName { get; set; }

        // Used for generic list element types, e.g. List<someclass>
        public string? ElementTypeName { get; set; }
    }

    // new PluginPreset() or new List<someclass>()
    public class NewExpression : Expression
    {
        public string ClassName { get; set; }

        public string? GenericTypeArgument { get; set; }

        public List<Expression> Arguments { get; set; } = new();
    }

    // Optional object initialiser:
    // new PluginPreset { Name = "Vocal", Enabled = true }
    public class ObjectInitializerExpression : Expression
    {
        public Expression Target { get; set; }

        public Dictionary<string, Expression> Properties { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }
}