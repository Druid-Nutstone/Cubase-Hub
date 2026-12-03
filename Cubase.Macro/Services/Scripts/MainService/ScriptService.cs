using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Window;
using System.IO;

namespace Cubase.Macro.Services.Scripts.MainService
{
    public class ScriptService : IScriptService
    {

        private readonly IMacroIntepreter intepreter;

        private readonly IScriptFunctionService functionService;

        private readonly IScriptLoader scriptLoader;

        private IMidiService midiService;

        private IWindowService windowService;

        public ScriptService(IMacroIntepreter macroIntepreter,
                             IMidiService midiService,
                             IWindowService windowService,
                             IScriptLoader scriptLoader,
                             IScriptFunctionService functionService)
        {
            this.intepreter = macroIntepreter;
            this.functionService = functionService;
            this.midiService = midiService;
            this.scriptLoader = scriptLoader;
            this.windowService = windowService;
            if (!Directory.Exists(CubaseMacroConstants.ScriptFolder))
            {
                Directory.CreateDirectory(CubaseMacroConstants.ScriptFolder);
            }
        }

        public ScriptService()
        {
        }

        public CubaseKeyCommandCollection GetMidiCommands()
        {
            return this.functionService.GetMidiCommands();
        }

        public CubaseScriptCommandCollection GetScriptCommands()
        {
            return this.functionService.GetScriptCommandsInfo();
        }

        public bool RunScript(string text, Action<string> onError, Action<string> onProgress)
        {
            onProgress("Checking Envrionment ..");
            if (!this.PreFlightChecks(onError))
            {
                return false;
            }
            var statements = this.scriptLoader.LoadScriptFromText(text, onError, onProgress, out ScriptInfo? scriptInfo);
            if (statements != null)
            {
                try
                {
                    this.intepreter.ProcessStatements(statements, onError, onProgress, scriptInfo);
                    return true;
                }
                catch (Exception ex)
                {
                    onError.Invoke($"Error parsing script: {ex.Message}");
                    return false;
                }
            }
            return false;
        }

        private bool PreFlightChecks(Action<string> onError)
        {
            bool isInitialised = false;
            if (!this.windowService.IsCubaseActive(false))
            {
                return false;
            }

            if (!this.midiService.Initialised)
            {

                this.midiService.Initialise();

                int count = 0;
                var tsk = Task.Run(() =>
                {
                    while (!this.midiService.Initialised)
                    {
                        if (count > 10)
                        {
                            break;
                        }
                        Thread.Sleep(500);
                        count++;
                    }
                    // but have we any tracks ?
                    count = 0;
                    while (this.midiService.TrackCollection.Count == 0)
                    {
                        if (count > 20)
                        {
                            break;
                        }
                        Thread.Sleep(500);
                        count++;
                    }
                    isInitialised = this.midiService.TrackCollection.Count > 0;
                });
                tsk.Wait();
            }
            else
            {
                int count = 0;
                var tsk = Task.Run(() =>
                {
                    // but have we any tracks ?
                    count = 0;
                    while (this.midiService.TrackCollection.Count == 0)
                    {
                        if (count > 20)
                        {
                            break;
                        }
                        Thread.Sleep(500);
                        count++;
                    }
                    isInitialised = this.midiService.TrackCollection.Count > 0;
                });
                tsk.Wait();
            }
            return isInitialised;
        }


        public bool RunScriptFromFileName(string fileName, Action<string> onError, Action<string> onProgress)
        {
            var statements = this.scriptLoader.LoadScriptFromFile(fileName, onError, onProgress, out ScriptInfo? scriptInfo);

            if (statements != null)
            {
                try
                {
                    this.intepreter.ProcessStatements(statements, onError, onProgress, scriptInfo);
                    return true;
                }
                catch (Exception ex)
                {
                    onError(ex.Message);
                    return false;
                }
            }
            else
            {
                return false;
            }

        }

        public List<string> GetLog()
        {
            return this.intepreter.GetLogs();
        }
    }
}
