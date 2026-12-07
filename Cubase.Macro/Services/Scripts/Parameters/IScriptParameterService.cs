using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public interface IScriptParameterService
    {
        void AddParameter(string name, object value, bool isPersisted = false, string? scriptName = null);

        LexVariable? GetParameter(string name);

        bool HaveParameter(string name);

        void AddFromMetaData(ScriptInfo? metaData);

        void AddFromScriptParameter(ScriptMetaDataParameter scriptMetaDataParameter);

        List<LexVariable>? GetScriptParameters(string scriptName);

        void Save();
    }
}
