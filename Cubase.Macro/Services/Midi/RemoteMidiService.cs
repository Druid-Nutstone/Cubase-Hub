using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Scripts.MainService;
using System.Diagnostics;

namespace Cubase.Macro.Services.Midi
{
    public class RemoteMidiService : IRemoteMidiService
    {
        private readonly IMidiService midiService;

        private readonly IScriptService scriptService;

        public RemoteMidiService(IMidiService midiService, IScriptService scriptService)
        {
            this.midiService = midiService;
            this.scriptService = scriptService;
        }

        public bool ProcessRemoteMidiCommand(CubaseKeyCommand cubaseKeyCommand, Action<string> onError)
        {
            switch (cubaseKeyCommand.Category)
            {
                case CubaseMacroConstants.Midi:
                    return this.RunMidi(cubaseKeyCommand, onError);
                case CubaseMacroConstants.Script:
                    return this.RunScript(cubaseKeyCommand, onError);
                default:
                    return false;
            }
        }

        public bool RunMidi(CubaseKeyCommand cubaseKeyCommand, Action<string> onError)
        {
            var haveMidiResponse = false;
            this.midiService.OnMidiResponse = (midiResponse) =>
            {
                if (midiResponse.Name == cubaseKeyCommand.Name) // maybe should check not and channel ?
                {
                    haveMidiResponse = true;
                }
            };
            var response = this.midiService.SendMidiMessage(cubaseKeyCommand, onError);
            if (!response)
            {
                return false;
            }
            return WaitUntil(() => { return haveMidiResponse; }, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(20));
        }

        private bool RunScript(CubaseKeyCommand cubaseKeyCommand, Action<string> onError)
        {
            var result = true;
            var scriptResult = this.scriptService.RunScriptFromFileName(cubaseKeyCommand.ScriptPath, (err) =>
            {
                result = false;
            }, (progress) => { });
            return result;
        }

        private bool WaitUntil(
               Func<bool> condition,
               TimeSpan timeout,
               TimeSpan? pollInterval = null)
        {
            ArgumentNullException.ThrowIfNull(condition);

            if (condition())
            {
                return true;
            }

            TimeSpan interval = pollInterval ?? TimeSpan.FromMilliseconds(50);
            var stopwatch = Stopwatch.StartNew();

            Task<bool> task = Task.Run(() =>
            {
                while (stopwatch.Elapsed < timeout)
                {
                    if (condition())
                    {
                        return true;
                    }

                    TimeSpan remaining = timeout - stopwatch.Elapsed;
                    if (remaining <= TimeSpan.Zero)
                    {
                        break;
                    }

                    Thread.Sleep(remaining < interval ? remaining : interval);
                }

                return condition();
            });

            return task.GetAwaiter().GetResult();
        }
    }
}
