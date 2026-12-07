using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public class ScriptParameterService : IScriptParameterService
    {
        private LexVariableCollection variables = new LexVariableCollection();

        public ScriptParameterService()
        {
            this.variables = LexVariableCollection.Load();
        }

        public void AddParameter(string name, object value, bool IsPersisted = false, string? scriptName = null)
        {
            var existingVar = this.variables.FirstOrDefault(v => v.Name == name);
            if (existingVar != null)
            {
                existingVar.Value = value;
                existingVar.ValueType = value.GetType().ToString();
                return;
            }

            this.variables.Add(new LexVariable()
            {
                Name = name,
                Value = value,
                ValueType = value.GetType().ToString(),
                ScriptName = scriptName,
                IsPersisted = IsPersisted
            });
        }

        public bool HaveParameter(string name)
        {
            return this.variables.Any(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void AddFromScriptParameter(ScriptMetaDataParameter scriptMetaDataParameter)
        {
            if (!this.variables.HaveVariable(scriptMetaDataParameter.Name))
            {
                this.AddParameter(scriptMetaDataParameter.Name, scriptMetaDataParameter.Value, scriptMetaDataParameter.isPersisted);
            }
        }

        public void AddFromMetaData(ScriptInfo? metaData)
        {
            if (metaData != null && metaData.Parameters != null)
            {
                foreach (var param in metaData.Parameters)
                {
                    this.AddFromScriptParameter(param);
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

        public void Save()
        {
            this.variables.Save();
        }
    }
}
