namespace Cubase.Macro.Common.Models
{
    public class LexVariableCollection : List<LexVariable>
    {
        public LexVariable AddVariable(string name, object? value = null, string? scriptName = null)
        {
            LexVariable variable = this.FirstOrDefault(x => x.Name == name);
            if (variable != null)
            {
                variable.Value = value;
                variable.ScriptName = scriptName;
            }

            else
            {
                variable = new LexVariable() { Name = name, Value = value, ScriptName = scriptName };
                this.Add(variable);
            }
            return variable;
        }

        public LexVariable? GetVariableByName(string name)
        {
            return this.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<LexVariable> GetVariablesByScriptName(string scriptName)
        {
            return this.Where(x => x.ScriptName != null && x.ScriptName.Equals(scriptName, StringComparison.OrdinalIgnoreCase))
                       .ToList();
        }
    }

    public class LexVariable
    {
        public string Name { get; set; }

        public object? Value { get; set; }

        public Type ValueType { get; set; }

        public string? ScriptName { get; set; }
    }
}
