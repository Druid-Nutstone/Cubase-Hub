using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.MainService
{
    // cubase macro language (cl) services 
    public interface IScriptService
    {
        bool RunScript(string text, Action<string> onError, Action<string> onProgress);

        bool RunScriptFromFileName(string fileName, Action<string> onError, Action<string> onProgress);

        CubaseScriptCommandCollection GetScriptCommands();

        CubaseKeyCommandCollection GetMidiCommands();

        List<string> GetLog();
    }
}
