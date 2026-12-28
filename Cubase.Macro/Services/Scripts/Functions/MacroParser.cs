using Cubase.Macro.Common.Models;
using Lex.Tokens;
using System.Globalization;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class MacroParser
    {
        private readonly List<Token> _tokens;

        private readonly List<CommentToken> _docComments;
        private int _position;
        private Action<string> OnError;

        public MacroParser(IEnumerable<Token> tokens)
        {
            var tokenList = tokens.ToList();

            _docComments = tokenList
                .OfType<CommentToken>()
                .Where(c => c.Text.TrimStart().StartsWith("///"))
                .OrderBy(c => c.Line)
                .ToList();

            _tokens = tokenList
                .Where(t => t is not WhitespaceToken &&
                            t is not CommentToken)
                .ToList();
        }

        private Token Current =>
            _position < _tokens.Count ? _tokens[_position] : null;

        private Token Peek(int offset = 1)
        {
            int index = _position + offset;
            return index < _tokens.Count ? _tokens[index] : null;
        }

        private Token Advance()
        {
            Token token = Current;
            if (token != null)
                _position++;
            return token;
        }

        private bool Is(string value)
        {
            return Current != null &&
                   Current.Text.Equals(
                       value,
                       StringComparison.OrdinalIgnoreCase);
        }

        private bool Match(string value)
        {
            if (!Is(value))
                return false;

            Advance();
            return true;
        }

        private Token Expect(string value)
        {
            if (!Is(value))
                throw Error($"Expected '{value}'.");

            return Advance();
        }

        private Exception Error(string message)
        {
            if (Current == null)
                return new Exception($"Line end: {message}");

            return new Exception(
                $"Line {Current.Line}, Column {Current.Column}: {message}");
        }

        // ==========================================
        // PROGRAM & METADATA
        // ==========================================

        public MacroScriptMetaData? ParseScriptMetaData(
            Action<string> onError,
            bool processStatements = true)
        {
            OnError = onError;

            try
            {
                var script = new MacroScriptMetaData();

                while (Is("["))
                {
                    Expect("[");

                    if (Current is not IdToken)
                        throw Error("Expected metadata name.");

                    string key = Advance().Text;

                    Expect("(");

                    if (key.Equals(
                        "Parameter",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        var parameter = ParseParameterMetadata();
                        script.Parameters.Add(parameter);
                    }
                    else if (key.Equals("Import", StringComparison.OrdinalIgnoreCase))
                    {
                        string importName = ParseImportMetadata();
                        script.Imports.Add(importName);
                    }
                    else
                    {
                        if (Current is not StringToken)
                            throw Error(
                                $"Expected string value for metadata '{key}'.");

                        string value =
                            UnquoteStringToken(Advance().Text);

                        script.Metadata[key] = value;
                    }

                    Expect(")");
                    Expect("]");
                }

                if (processStatements)
                {
                    while (Current != null)
                        script.Statements.Add(ParseStatement());
                }

                return script;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
                return null;
            }
        }

        private string ParseImportMetadata()
        {
            if (Current is not StringToken)
                throw Error("Expected script name string for [Import(...)].");

            string scriptName = UnquoteStringToken(Advance().Text).Trim();

            if (string.IsNullOrWhiteSpace(scriptName))
                throw Error("Import script name cannot be empty.");

            return scriptName;
        }

        private ScriptMetaDataParameter ParseParameterMetadata()
        {
            if (Current is not StringToken)
                throw Error("Expected parameter name.");

            string name = UnquoteStringToken(Advance().Text);

            Expect(",");

            object? value = ParseMetadataValue();

            Advance();

            object? isPersisted = ParseMetadataValue();

            return new ScriptMetaDataParameter
            {
                Name = name,
                Value = value,
                isPersisted = isPersisted is bool b && b
            };
        }

        private object? ParseMetadataValue()
        {
            if (Current == null)
                throw Error("Expected parameter value.");

            if (Current is StringToken)
                return UnquoteStringToken(Advance().Text);

            if (Current is NumberToken)
            {
                string raw = Advance().Text;

                if (int.TryParse(raw, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int intValue))
                    return intValue;

                if (double.TryParse(raw, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double doubleValue))
                    return doubleValue;

                throw Error($"Invalid numeric parameter value '{raw}'.");
            }

            if (Match("true")) return true;
            if (Match("false")) return false;
            if (Match("null")) return null;

            throw Error("Unsupported parameter value.");
        }

        public List<Statement> Parse(Action<string> onError)
        {
            try
            {
                var parsedStatements = ParseScriptMetaData(onError);
                if (parsedStatements != null)
                {
                    return parsedStatements.Statements;
                }
                else
                {
                    return new List<Statement>();
                }
            }
            catch (Exception ex)
            {
                onError(ex.Message);
                return new List<Statement>();
            }
        }

        private static string UnquoteStringToken(string raw)
        {
            if (raw.Length >= 2 &&
                ((raw[0] == '"' && raw[^1] == '"') ||
                 (raw[0] == '\'' && raw[^1] == '\'')))
            {
                return raw.Substring(1, raw.Length - 2);
            }

            return raw;
        }

        // ==========================================
        // STATEMENTS
        // ==========================================

        private Statement ParseStatement()
        {
            if (Match("var"))
                return ParseVariableDeclaration();

            if (Match("class"))
                return ParseClassDeclaration();

            if (Match("function"))
                return ParseFunctionDeclaration();

            if (Match("return"))
                return ParseReturnStatement();

            if (Match("exit"))
                return new ExitStatement();

            if (Match("if"))
                return ParseIfStatement();

            if (Match("while"))
                return ParseWhileStatement();

            if (Match("foreach"))
                return ParseForEachStatement();

            // Assignment targets can be variables or member chains, e.g.
            // preset.Name = "Vocal" or preset.EQ.LowCut = 100.
            // Save the position because this is only a look-ahead parse.
            if (Current is IdToken)
            {
                int savedPosition = _position;

                Expression target = new VariableExpression
                {
                    Name = Advance().Text
                };

                target = ParsePostfixExpression(target);

                if (Match("="))
                {
                    return new AssignmentStatement
                    {
                        Name = target is VariableExpression variable
                            ? variable.Name
                            : string.Empty,
                        Target = target,
                        Value = ParseExpression()
                    };
                }

                _position = savedPosition;
            }

            return new ExpressionStatement
            {
                Expression = ParseExpression()
            };
        }

        // ==========================================
        // CLASS DECLARATIONS
        // ==========================================

        // Example:
        // class PluginPreset
        //     property Name as string
        //     property Enabled as boolean = true
        //     property Items as List<someclass>
        // end class
        private ClassDeclaration ParseClassDeclaration()
        {
            if (Current is not IdToken)
                throw Error("Expected class name.");

            string className = Advance().Text;

            var declaration = new ClassDeclaration
            {
                Name = className
            };

            while (Current != null && !IsEndClass())
            {
                if (Match("property"))
                {
                    declaration.Properties.Add(ParsePropertyDeclaration());
                }
                else
                {
                    throw Error("Expected a property declaration or 'end class'.");
                }
            }

            if (Current == null)
                throw Error($"Class '{className}' is missing 'end class'.");

            Expect("end");
            Expect("class");

            return declaration;
        }

        private PropertyDeclaration ParsePropertyDeclaration()
        {
            if (Current is not IdToken)
                throw Error("Expected property name.");

            string propertyName = Advance().Text;

            Expect("as");

            if (Current == null)
                throw Error("Expected property type.");

            string typeName = Advance().Text;

            ScriptType propertyType;
            string? customTypeName = null;

            switch (typeName.ToLowerInvariant())
            {
                case "any":
                    propertyType = ScriptType.Any;
                    break;
                case "string":
                    propertyType = ScriptType.String;
                    break;
                case "number":
                    propertyType = ScriptType.Number;
                    break;
                case "boolean":
                case "bool":
                    propertyType = ScriptType.Boolean;
                    break;
                case "object":
                    propertyType = ScriptType.Object;
                    break;
                case "list":
                    propertyType = ScriptType.List;
                    break;
                default:
                    // A type name not built into the language is treated as
                    // another script-defined class, e.g. EQSettings.
                    propertyType = ScriptType.Object;
                    customTypeName = typeName;
                    break;
            }

            string? elementTypeName = null;
            if (propertyType == ScriptType.List && Match("<"))
            {
                if (Current == null)
                    throw Error("Expected list element type after '<'.");

                elementTypeName = Advance().Text;
                Expect(">");
            }

            Expression? defaultValue = null;
            if (Match("="))
                defaultValue = ParseExpression();

            return new PropertyDeclaration
            {
                Name = propertyName,
                Type = propertyType,
                CustomTypeName = customTypeName,
                ElementTypeName = elementTypeName,
                DefaultValue = defaultValue
            };
        }

        private bool IsEndClass()
        {
            return Is("end") && IsNext("class");
        }

        // ==========================================
        // VARIABLE DECLARATION
        // ==========================================

        private Statement ParseVariableDeclaration()
        {
            if (Current is not IdToken)
                throw Error("Expected variable name.");

            string name = Advance().Text;

            Expect("=");

            return new VariableDeclaration
            {
                Name = name,
                Value = ParseExpression()
            };
        }

        // ==========================================
        // FUNCTION DECLARATIONS
        // ==========================================

        private FunctionDeclaration ParseFunctionDeclaration()
        {
            if (Current is not IdToken)
                throw Error("Expected function name.");

            int functionLine = Current?.Line ?? 0;

            string functionName = Advance().Text;

            Expect("(");

            var parameters = new List<string>();

            if (!Match(")"))
            {
                do
                {
                    if (Current is not IdToken)
                        throw Error("Expected parameter name.");

                    parameters.Add(Advance().Text);

                } while (Match(","));

                Expect(")");
            }

            var function = new FunctionDeclaration
            {
                Name = functionName,
                Parameters = parameters, // match your FunctionDeclaration property name
                Help = ExtractDocHelpBeforeLine(functionLine)
            };

            while (Current != null && !IsEndFunction())
            {
                function.BodyStatements.Add(ParseStatement());
            }

            if (Current == null)
                throw Error(
                    $"Function '{functionName}' is missing 'end function'.");

            Expect("end");
            Expect("function");

            return function;
        }

        private FunctionHelp? ExtractDocHelpBeforeLine(int declarationLine)
        {
            if (_docComments.Count == 0 || declarationLine <= 1)
                return null;

            // Collect contiguous /// comments ending at declarationLine - 1.
            var commentsByLine = _docComments
                .GroupBy(c => c.Line)
                .ToDictionary(g => g.Key, g => g.Last().Text);

            int line = declarationLine - 1;
            if (!commentsByLine.ContainsKey(line))
                return null;

            var block = new List<string>();
            while (line > 0 && commentsByLine.TryGetValue(line, out string? text))
            {
                block.Add(text);
                line--;
            }

            block.Reverse();

            var help = new FunctionHelp();
            var summaryLines = new List<string>();

            var returnLines = new List<string>();

            foreach (string rawLine in block)
            {
                string text = rawLine.TrimStart();
                if (text.StartsWith("///"))
                    text = text[3..].Trim();

                if (text.StartsWith("@param ", StringComparison.OrdinalIgnoreCase))
                {
                    string rest = text[7..].TrimStart();
                    int spaceIdx = rest.IndexOfAny(new[] { ' ', '\t' });
                    if (spaceIdx > 0)
                    {
                        string paramName = rest[..spaceIdx].Trim();
                        string paramDesc = rest[(spaceIdx + 1)..].Trim();
                        help.Parameters[paramName] = paramDesc;
                    }
                    else if (rest.Length > 0)
                    {
                        help.Parameters[rest] = string.Empty;
                    }
                }
                else if (TryExtractTag(text, "@returns", out string returnDesc) ||
                         TryExtractTag(text, "@return", out returnDesc))
                {
                    if (!string.IsNullOrWhiteSpace(returnDesc))
                        returnLines.Add(returnDesc);
                }
                else if (!string.IsNullOrWhiteSpace(text))
                {
                    summaryLines.Add(text);
                }
            }

            help.Summary = string.Join(" ", summaryLines);
            help.Returns = returnLines.Count > 0 ? string.Join(" ", returnLines) : null;
            return help;
        }

        private static bool TryExtractTag(string text, string tag, out string value)
        {
            value = string.Empty;

            if (!text.StartsWith(tag, StringComparison.OrdinalIgnoreCase))
                return false;

            if (text.Length == tag.Length)
                return true;

            char next = text[tag.Length];
            if (!char.IsWhiteSpace(next) && next != ':')
                return false;

            value = text[tag.Length..].TrimStart(' ', '\t', ':').Trim();
            return true;
        }

        private ReturnStatement ParseReturnStatement()
        {
            return new ReturnStatement
            {
                Value = ParseExpression()
            };
        }

        private bool IsEndFunction()
        {
            return Is("end") && IsNext("function");
        }

        private bool IsNext(string value)
        {
            return Peek()?.Text.Equals(
                value,
                StringComparison.OrdinalIgnoreCase) == true;
        }

        // ==========================================
        // WHILE ... END WHILE
        // ==========================================

        private WhileStatement ParseWhileStatement()
        {
            var statement = new WhileStatement
            {
                Condition = ParseExpression()
            };

            while (Current != null && !Is("end"))
            {
                statement.BodyStatements.Add(ParseStatement());
            }

            Expect("end");
            Match("while");

            return statement;
        }

        // ==========================================
        // FOREACH ... END FOREACH
        // ==========================================

        private ForEachStatement ParseForEachStatement()
        {
            var statement = new ForEachStatement();

            Expect("(");
            Expect("var");

            if (Current is not IdToken)
                throw Error("Expected foreach variable name.");

            statement.VariableName = Advance().Text;

            Expect("in");

            statement.Collection = ParseExpression();

            Expect(")");

            // Parse loop body, including nested statements.
            while (Current != null && !IsEndForEach())
            {
                statement.BodyStatements.Add(ParseStatement());
            }

            if (Current == null)
                throw Error(
                    $"Foreach loop for '{statement.VariableName}' is missing 'end foreach'.");

            Expect("end");
            Expect("foreach");

            return statement;
        }

        private bool IsEndForEach()
        {
            return Is("end") && IsNext("foreach");
        }

        // ==========================================
        // IF / THEN / ELSE / END IF
        // ==========================================

        private IfStatement ParseIfStatement()
        {
            var statement = new IfStatement();

            statement.Condition = ParseExpression();

            Expect("then");

            while (Current != null &&
                   !Is("else") &&
                   !Is("end"))
            {
                statement.ThenStatements.Add(ParseStatement());
            }

            if (Match("else"))
            {
                while (Current != null && !Is("end"))
                {
                    statement.ElseStatements.Add(ParseStatement());
                }
            }

            Expect("end");
            Expect("if");

            return statement;
        }

        // ==========================================
        // EXPRESSIONS
        // ==========================================

        private Expression ParseExpression()
        {
            return ParseOrExpression();
        }

        // ==========================================
        // LOGICAL OR
        // ==========================================

        private Expression ParseOrExpression()
        {
            Expression left = ParseAndExpression();

            while (Is("or") || Is("||"))
            {
                string op = Advance().Text;

                Expression right = ParseAndExpression();

                left = new BinaryExpression
                {
                    Left = left,
                    Operator = op,
                    Right = right
                };
            }

            return left;
        }

        // ==========================================
        // LOGICAL AND
        // ==========================================

        private Expression ParseAndExpression()
        {
            Expression left = ParseComparisonExpression();

            while (Is("and") || Is("&&"))
            {
                string op = Advance().Text;

                Expression right = ParseComparisonExpression();

                left = new BinaryExpression
                {
                    Left = left,
                    Operator = op,
                    Right = right
                };
            }

            return left;
        }

        // ==========================================
        // COMPARISONS
        // ==========================================

        private Expression ParseComparisonExpression()
        {
            Expression left = ParseAdditiveExpression();

            if (Current is OperatorToken &&
                IsComparisonOperator(Current.Text))
            {
                string op = Advance().Text;

                Expression right = ParseAdditiveExpression();

                return new BinaryExpression
                {
                    Left = left,
                    Operator = op,
                    Right = right
                };
            }

            return left;
        }

        private bool IsComparisonOperator(string op)
        {
            return op == "==" ||
                   op == "!=" ||
                   op == ">" ||
                   op == "<" ||
                   op == ">=" ||
                   op == "<=";
        }

        // ==========================================
        // ADDITION / SUBTRACTION
        // ==========================================

        private Expression ParseAdditiveExpression()
        {
            Expression left = ParseMultiplicativeExpression();

            while (Current is OperatorToken &&
                   (Current.Text == "+" || Current.Text == "-"))
            {
                string op = Advance().Text;

                Expression right = ParseMultiplicativeExpression();

                left = new BinaryExpression
                {
                    Left = left,
                    Operator = op,
                    Right = right
                };
            }

            return left;
        }

        // ==========================================
        // MULTIPLICATION / DIVISION
        // ==========================================

        private Expression ParseMultiplicativeExpression()
        {
            Expression left = ParseUnaryExpression();

            while (Current is OperatorToken &&
                   (Current.Text == "*" ||
                    Current.Text == "/" ||
                    Current.Text == "%"))
            {
                string op = Advance().Text;

                Expression right = ParseUnaryExpression();

                left = new BinaryExpression
                {
                    Left = left,
                    Operator = op,
                    Right = right
                };
            }

            return left;
        }

        // ==========================================
        // UNARY
        // ==========================================

        private Expression ParseUnaryExpression()
        {
            if (Match("!"))
            {
                return new UnaryExpression
                {
                    Operator = "!",
                    Operand = ParseUnaryExpression()
                };
            }

            if (Match("not"))
            {
                return new UnaryExpression
                {
                    Operator = "not",
                    Operand = ParseUnaryExpression()
                };
            }

            return ParsePrimary();
        }

        // ==========================================
        // PRIMARY EXPRESSIONS
        // ==========================================

        private Expression ParsePrimary()
        {
            if (Current == null)
                throw Error("Unexpected end of expression.");

            Expression expression;

            // Parenthesised expression
            if (Match("("))
            {
                expression = ParseExpression();
                Expect(")");

                return ParsePostfixExpression(expression);
            }

            // String
            if (Current is StringToken)
            {
                expression = new LiteralExpression
                {
                    Value = UnquoteStringToken(Advance().Text)
                };

                return expression;
            }

            // Number
            if (Current is NumberToken)
            {
                string value = Advance().Text;

                if (!double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double number))
                {
                    throw Error($"Invalid number '{value}'.");
                }

                return new LiteralExpression
                {
                    Value = number
                };
            }

            // Boolean / null
            if (Current is KeywordToken)
            {
                if (Match("null"))
                    return new LiteralExpression { Value = null };

                if (Match("true"))
                    return new LiteralExpression { Value = true };

                if (Match("false"))
                    return new LiteralExpression { Value = false };
            }

            // New script object or generic list: new PluginPreset(), new List<someclass>()
            if (Match("new"))
            {
                if (Current == null)
                    throw Error("Expected type name after 'new'.");

                string className = Advance().Text;
                string? genericTypeArgument = null;

                if (Match("<"))
                {
                    if (Current == null)
                        throw Error("Expected generic type argument after '<'.");

                    genericTypeArgument = Advance().Text;
                    Expect(">");
                }

                Expect("(");

                return new NewExpression
                {
                    ClassName = className,
                    GenericTypeArgument = genericTypeArgument,
                    Arguments = ParseArgumentList()
                };
            }

            // Identifier: lambda parameter, function call or variable.
            // Lambda syntax: item => item.Name == "Audio"
            if (Current is IdToken)
            {
                string name = Advance().Text;

                // Check for a lambda before interpreting this as a variable.
                if (Match("=>"))
                {
                    return new LambdaExpression
                    {
                        ParameterName = name,
                        Body = ParseExpression()
                    };
                }

                if (Match("("))
                    expression = ParseFunctionCall(name);
                else
                    expression = new VariableExpression
                    {
                        Name = name
                    };

                return ParsePostfixExpression(expression);
            }

            throw Error("Unexpected token in expression.");
        }

        // ==========================================
        // POSTFIX EXPRESSIONS
        // Member access: track.Type
        // Chained access: track.Channel.Volume
        // ==========================================

        private Expression ParsePostfixExpression(Expression expression)
        {
            while (Match("."))
            {
                if (Current is not IdToken)
                    throw Error("Expected member name after '.'.");

                string memberName = Advance().Text;

                // A member followed by '(' is a method call:
                // tracks.Where(...) or tracks.Select(...).
                if (Match("("))
                {
                    expression = new CollectionMethodCallExpression
                    {
                        Target = expression,
                        MethodName = memberName,
                        Arguments = ParseArgumentList()
                    };

                    continue;
                }

                // Otherwise this is ordinary property/field access:
                // track.Name or track.Channel.Volume.
                expression = new MemberAccessExpression
                {
                    Target = expression,
                    MemberName = memberName
                };
            }

            return expression;
        }

        // ==========================================
        // FUNCTION CALLS
        // ==========================================

        private Expression ParseFunctionCall(string name)
        {
            return new FunctionCallExpression
            {
                Name = name,
                Arguments = ParseArgumentList()
            };
        }

        // Parses arguments after the opening '(' has already been consumed.
        // Used by both normal function calls and collection method calls.
        private List<Expression> ParseArgumentList()
        {
            var arguments = new List<Expression>();

            if (Match(")"))
                return arguments;

            do
            {
                arguments.Add(ParseExpression());

            } while (Match(","));

            Expect(")");

            return arguments;
        }
    }
}