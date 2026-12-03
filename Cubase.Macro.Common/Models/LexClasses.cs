using System.Text.Json;

namespace Cubase.Macro.Common.Models
{
    public class LexVariableCollection : List<LexVariable>
    {
        private static string ScriptParameterFileName = Path.Combine(CubaseMacroConstants.ScriptFolder, "ScriptVariables.json");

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

        public bool HaveVariable(string name)
        {
            return this.Any(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void Save()
        {
            var asJson = JsonSerializer.Serialize(this.Where(x => x.IsPersisted), new JsonSerializerOptions() { WriteIndented = true });
            File.WriteAllText(ScriptParameterFileName, asJson);
        }

        public static LexVariableCollection Load()
        {
            if (File.Exists(ScriptParameterFileName))
            {
                var scriptJson = File.ReadAllText(ScriptParameterFileName);
                var baseCollection = JsonSerializer.Deserialize<LexVariableCollection>(scriptJson);
                foreach (var parameter in baseCollection)
                {
                    if (parameter?.Value?.GetType() == typeof(JsonElement))
                    {
                        var jsonElement = (JsonElement)parameter.Value;
                        switch (jsonElement.ValueKind)
                        {
                            case JsonValueKind.Number:
                                if (jsonElement.TryGetInt32(out var asInt))
                                {
                                    parameter.Value = asInt;
                                }
                                break;
                            case JsonValueKind.True:
                                parameter.Value = true;
                                break;
                            case JsonValueKind.False:
                                parameter.Value = true;
                                break;
                            case JsonValueKind.String:
                                parameter.Value = jsonElement.GetString();
                                break;
                        }
                    }
                }
                return baseCollection;
            }
            else
            {
                return new LexVariableCollection();
            }
        }
    }

    public class LexVariable
    {
        public string Name { get; set; }

        public object? Value { get; set; }

        public string ValueType { get; set; }

        public string? ScriptName { get; set; }

        public bool IsPersisted { get; set; } = false;
    }
}
