namespace Cubase.Macro.Services.Scripts.Functions
{
    public interface IMacroIntepreter
    {
        void ProcessStatements(List<Statement> statments, Action<string> onError, Action<string> onProgress);

        List<string> GetLogs();

    }
}
