using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts
{
    public class MacroScriptMetaData
    {
        public Dictionary<string, string> Metadata { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<Statement> Statements { get; } = new();

        public List<ScriptMetaDataParameter> Parameters { get; } = new();

        public List<string> Imports { get; } = new();

        public string? Name => Metadata.TryGetValue("Name", out var value) ? value : null;
        public string? Description => Metadata.TryGetValue("Description", out var value) ? value : null;
        public List<FunctionDeclaration>? GetScriptFunctions()
        {
            if (Statements != null)
            {
                return Statements.OfType<FunctionDeclaration>().ToList();
            }
            return null;
        }


    }


}
