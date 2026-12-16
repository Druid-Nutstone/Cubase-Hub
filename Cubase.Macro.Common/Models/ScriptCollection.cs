namespace Cubase.Macro.Common.Models
{
    public class ScriptCollection : List<ScriptInfo>
    {
    }

    public class ScriptInfo
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public List<ScriptMetaDataParameter> Parameters { get; set; } = new();

        public List<string> Imports { get; set; } = new();

        public string ScriptPath { get; set; }

        public DateTime LastModified { get; set; }

    }

    public class ScriptMetaDataParameter
    {
        public string Name { get; set; }
        public object? Value { get; set; } = null;
        public bool isPersisted { get; set; } = false;

        public List<string> Imports { get; } = new();
    }

}
