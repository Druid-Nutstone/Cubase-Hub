using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public class ScriptParameterService : IScriptParameterService
    {
        private LexVariableCollection variables = new LexVariableCollection();

        public void AddParameter(string name, object value)
        {
            this.variables.Add(new LexVariable()
            {
                Name = name,
                Value = value,
                ValueType = value.GetType()
            });
        }

        public LexVariable? GetParameter(string name)
        {
            return this.variables.GetVariableByName(name);
        }
    }
}
