using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public interface IMacroIntepreter
    {
        List<string> DebugLog { get; }

        List<string> ScriptLog { get; }

        bool ProcessStatements(List<Statement> statments, Action<string> onError, Action<string> onProgress, ScriptInfo? scriptInfo);

        void InitialiseSytaxChecking();

    }
}
