using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public interface IMacroIntepreter
    {
        bool ProcessStatements(List<Statement> statments, Action<string> onError, Action<string> onProgress, ScriptInfo? scriptInfo);

        List<string> GetLogs();

    }
}
