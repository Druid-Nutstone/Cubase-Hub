using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public class ScriptParameterService : IScriptParameterService
    {
        private LexVariableCollection variables = new LexVariableCollection();

        public void AddParameter(string name, object value, string? scriptName = null)
        {

            var existingVar = this.variables.FirstOrDefault(v => v.Name == name);
            if (existingVar != null)
            {
                existingVar.Value = value;
                existingVar.ValueType = value.GetType();
                return;
            }

            this.variables.Add(new LexVariable()
            {
                Name = name,
                Value = value,
                ValueType = value.GetType(),
                ScriptName = scriptName
            });
        }

        public void AddFromMetaData(ScriptInfo? metaData)
        {
            if (metaData != null && metaData.Parameters != null)
            {
                foreach (var param in metaData.Parameters)
                {
                    this.AddParameter(param.Name, param.Value);
                }
            }

        }



        public LexVariable? GetParameter(string name)
        {
            return this.variables.GetVariableByName(name);
        }

        public List<LexVariable>? GetScriptParameters(string scriptName)
        {
            return this.variables.GetVariablesByScriptName(scriptName);
        }
    }
}
