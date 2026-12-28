using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;

namespace Cubase.Macro.Services.Scripts.MainService
{
    // cubase macro language (cl) services 
    public interface IScriptService
    {
        ScriptResult RunScript(string text, Action<string> onError, Action<string> onProgress);

        ScriptResult DebugScript(string text, Action<string> onError,
                              Action<string> onProgress);

        bool RunScriptFromFileName(string fileName, Action<string> onError, Action<string> onProgress);

        CubaseScriptCommandCollection GetScriptCommands();

        CubaseKeyCommandCollection GetMidiCommands();

        MacroScriptMetaData? GetScriptFromText(string text, Action<string> onError);

        MacroScriptMetaData? GetScriptFromFile(string fileName, Action<string> onError);

    }
}
