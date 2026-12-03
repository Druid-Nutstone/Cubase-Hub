using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public interface IScriptParameterService
    {
        void AddParameter(string name, object value, string? scriptName = null);

        LexVariable? GetParameter(string name);

        void AddFromMetaData(ScriptInfo? metaData);

        List<LexVariable>? GetScriptParameters(string scriptName);
    }
}
