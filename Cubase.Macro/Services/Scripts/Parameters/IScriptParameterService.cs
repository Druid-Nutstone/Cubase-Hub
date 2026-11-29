using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Parameters
{
    public interface IScriptParameterService
    {
        void AddParameter(string name, object value);

        LexVariable? GetParameter(string name);
    }
}
