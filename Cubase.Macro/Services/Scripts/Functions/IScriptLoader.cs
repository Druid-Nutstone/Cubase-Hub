using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public interface IScriptLoader
    {
        List<Statement> LoadScriptFromFile(string fileName, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation);

        ScriptCollection GetScripts();

        List<Statement> LoadScriptFromText(string scriptText, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation);

        List<Statement>? LoadScriptFromScriptName(string scriptName, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation);

        ScriptInfo? GetScriptFromFile(string fileName);

    }
}
