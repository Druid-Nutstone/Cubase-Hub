using Lex;
using Lex.Dsl;
using Lex.Parser;
using Lex.Tokens;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class LexParser
    {
        public LexParser()
        {

        }


        public List<Token> Parse(string macroText)
        {
            var tokens = new List<Token>();

            using LexicalParser parser = LexicalParserFactory.CreateFrom("""
                standard comments
                keywords 'var', 'if', 'then', 'else', 'end', 'null', 'while', 'true', 'false', 'and', 'or', 'not', 'exit'
                identifiers
                numbers
                double quoted strings
                bounders
                predefined operators
                whitespace
              """);

            parser.SetSource(macroText.AsReader());
            try
            {
                while (!parser.IsAtEnd())
                {
                    tokens.Add(parser.GetNextToken());
                    //var typ = token.GetType();
                    //Console.WriteLine(token);
                }
            }
            catch (Exception ex)
            {
                // nop
            }
            return tokens;
        }
    }
}
