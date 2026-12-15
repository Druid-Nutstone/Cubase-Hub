using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public interface IScriptFunctionService
    {
        IEnumerable<string> Functions { get; }

        object ExecuteFunction(FunctionCallExpression functionCall,
                               Action<string> onError,
                               Action<string> onProgress,
                               LexVariableCollection allVariables,
                               LexVariable? variable = null,
                               List<string>? scriptLog = null);

        CubaseScriptCommandCollection GetScriptCommandsInfo();
        CubaseKeyCommandCollection GetMidiCommands();

    }
}
