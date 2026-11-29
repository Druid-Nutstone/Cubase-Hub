namespace Cubase.Macro.Common.Models
{
    public class ScriptParameterCollection : List<ScriptParameter>
    {
    }


    public class ScriptParameter
    {
        public string Name { get; set; }

        public object Value { get; set; }

    }
}
