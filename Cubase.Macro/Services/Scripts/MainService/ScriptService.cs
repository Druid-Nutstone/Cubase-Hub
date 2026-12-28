using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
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

        public ScriptResult DebugScript(string text, Action<string> onError,
                              Action<string> onProgress)
        {
            var tempScriptFile = Path.Combine(Path.GetTempPath(), "ScriptTemp.nln");
            System.IO.File.WriteAllText(tempScriptFile, text);
            var statements = this.scriptLoader.LoadScriptFromFile(tempScriptFile, onError, onProgress, out ScriptInfo? scriptInfo);
            if (statements != null)
            {
                try
                {
                    this.intepreter.InitialiseSytaxChecking();
                    var result = this.intepreter.ProcessStatements(statements, onError, onProgress, scriptInfo);
                    return !result ? ScriptResult.CreateError(this.intepreter.DebugLog, this.intepreter.ScriptLog)
                                   : ScriptResult.Create(this.intepreter.DebugLog, this.intepreter.ScriptLog);
                }
                catch (Exception ex)
                {
                    this.intepreter.DebugLog.Add(ex.Message);
                    // onError.Invoke($"Error parsing script: {ex.Message}");
                    return ScriptResult.CreateError(this.intepreter.DebugLog, this.intepreter.ScriptLog);
                }
            }
            return ScriptResult.CreateError();
        }

        public ScriptResult RunScript(string text,
                              Action<string> onError,
                              Action<string> onProgress)
        {
            onProgress("Checking Envrionment ..");
            if (!this.PreFlightChecks(onError))
            {
                return ScriptResult.CreateError();
            }

            // save script to tempfile 
            var tempScriptFile = Path.Combine(Path.GetTempPath(), "ScriptTemp.nln");
            System.IO.File.WriteAllText(tempScriptFile, text);

            var statements = this.scriptLoader.LoadScriptFromFile(tempScriptFile, onError, onProgress, out ScriptInfo? scriptInfo);
            if (statements != null)
            {
                try
                {
                    var result = this.intepreter.ProcessStatements(statements, onError, onProgress, scriptInfo);
                    return !result ? ScriptResult.CreateError(this.intepreter.DebugLog, this.intepreter.ScriptLog)
                                   : ScriptResult.Create(this.intepreter.DebugLog, this.intepreter.ScriptLog);
                }
                catch (Exception ex)
                {
                    this.intepreter.DebugLog.Add(ex.Message);
                    onError.Invoke($"Error parsing script: {ex.Message}");
                    return ScriptResult.CreateError(this.intepreter.DebugLog, this.intepreter.ScriptLog);
                }
            }
            return ScriptResult.CreateError();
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
            if (!isInitialised)
            {
                onError.Invoke("Could not initialise the midi connection");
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

        public MacroScriptMetaData? GetScriptFromText(string text, Action<string> onError)
        {
            var scriptParser = new MacroParser(new LexParser().Parse(text));
            return scriptParser.ParseScriptMetaData(onError);

        }

        public MacroScriptMetaData? GetScriptFromFile(string fileName, Action<string> onError)
        {
            if (!Path.IsPathFullyQualified(fileName))
            {
                fileName = this.scriptLoader.GetFullyQualifiedScriptName(fileName, onError);
            }
            if (string.IsNullOrEmpty(fileName)) return null;
            if (!System.IO.File.Exists(fileName))
            {
                onError($"File {fileName} does not exist");
                return null;
            }
            var scriptText = System.IO.File.ReadAllText(fileName);
            return GetScriptFromText(scriptText, onError);
        }
    }
}
