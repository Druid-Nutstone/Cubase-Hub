using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class MockFunctionService : IScriptFunctionService
    {
        public IEnumerable<string> Functions => ["ExecuteMidi", "GetTracks", "Log"];

        private LexVariableCollection AllVariables = new LexVariableCollection();

        private List<string> scriptLog;

        private Action<string> OnError;

        public object ExecuteFunction(FunctionCallExpression functionCall,
                                      Action<string> onError,
                                      Action<string> onProgress,
                                      LexVariableCollection allVariables,
                                      LexVariable? variable = null,
                                      List<string>? scriptLog = null)
        {
            this.OnError = onError;
            this.scriptLog = scriptLog;
            this.AllVariables.AddRange(allVariables);
            switch (functionCall.Name.ToLower())
            {
                case "gettracks":
                    return new TrackCollection()
                    {
                        new Track() { Name = "Track 1", Selected = true, TrackType = "Audio"},
                        new Track() { Name = "Track 2", Selected = true, TrackType = "Midi" },
                    };
                case "error":
                    return this.MockError(functionCall, variable);
                case "executemidi":
                    return true;
                case "log":
                    return MockLog(functionCall, variable);
            }
            return null;
        }

        public object MockError(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            var logText = string.Join(' ', args.ToArray());
            this.OnError?.Invoke(logText);
            return true;
        }

        private object MockLog(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            var logText = string.Join(' ', args.ToArray());
            this.LogScript(logText);
            return true;
        }

        public CubaseKeyCommandCollection GetMidiCommands()
        {
            throw new NotImplementedException();
        }

        public CubaseScriptCommandCollection GetScriptCommandsInfo()
        {
            throw new NotImplementedException();
        }

        private List<string> GetFunctionArgumentsAsString(FunctionCallExpression functionCallExpression)
        {
            var args = new List<string>();

            if (functionCallExpression?.Arguments == null)
            {
                return new List<string>();
            }

            foreach (var item in functionCallExpression.Arguments)
            {
                if (item is LiteralExpression varLit)
                {
                    args.Add(varLit.Value?.ToString() ?? string.Empty);
                }
                if (item is VariableExpression varVariable)
                {
                    var lexVar = this.AllVariables.GetVariableByName(varVariable.Name);
                    args.Add(lexVar.Value?.ToString() ?? string.Empty);
                }
            }
            return args;
        }

        private void LogScript(string msg)
        {
            if (this.scriptLog != null)
            {
                this.scriptLog.Add($"{DateTime.Now.TimeOfDay.ToString()} SCRIPTLOG - {msg}");
            }
        }
    }
}
