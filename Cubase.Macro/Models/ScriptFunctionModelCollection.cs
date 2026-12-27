namespace Cubase.Macro.Models
{
    public class ScriptFunctionModelCollection : List<ScriptFunctionModel>
    {
        public IEnumerable<string> GetFunctionNames()
        {
            return this.Where(y => y.Source != ScriptFunctionSource.Midi && y.Source != ScriptFunctionSource.Midi)
                       .Select(x => x.Name);
        }

        public IEnumerable<ScriptFunctionModel> GetBySourceType(ScriptFunctionSource scriptFunctionSource)
        {
            return this.Where(x => x.Source == scriptFunctionSource);
        }
    }

    public class ScriptFunctionModel
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public List<ScriptParameter> Parameters { get; set; } = new();

        public string Returns { get; set; }

        public ScriptFunctionSource Source { get; set; } = ScriptFunctionSource.Unknown;
    }

    public class ScriptParameter
    {
        public string Name { get; set; }

        public string Value { get; set; }
    }

    public enum ScriptFunctionSource
    {
        Midi = 0,
        Internal = 1,
        Local = 2,

        Imports = 3,

        Unknown = 99
    }
}
