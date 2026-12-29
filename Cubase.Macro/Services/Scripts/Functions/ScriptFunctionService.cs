using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.Scripts.Parameters;
using Cubase.Macro.Services.Scripts.Project;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class ScriptFunctionService : IScriptFunctionService
    {
        private Dictionary<string, Func<FunctionCallExpression, LexVariable?, object>> functions;

        public IEnumerable<string> Functions => functions.Select(x => x.Key);

        private Action<string>? OnError;

        private Action<string>? OnProgress;

        private readonly IMidiService midiService;

        private readonly IScriptLoader scriptLoader;

        private readonly IServiceProvider serviceProvider;

        private readonly IScriptParameterService scriptParameterService;

        private readonly IScriptProjectService scriptProjectService;

        private readonly ILogger<ScriptFunctionService> logger;

        private CubaseKeyCommandCollection midiCommands;

        private LexVariableCollection AllVariables;

        private List<string>? scriptLog;

        private int delayBetweenCommands = 50; // default to 50 milliseconds between each command or midi call

        private bool midiInitialised = false;

        public ScriptFunctionService(IMidiService midiService,
                                     ILogger<ScriptFunctionService> logger,
                                     IScriptLoader scriptLoader,
                                     IScriptParameterService scriptParameterService,
                                     IScriptProjectService scriptProjectService,
                                     IServiceProvider serviceProvider)
        {
            this.logger = logger;
            this.functions = new Dictionary<string, Func<FunctionCallExpression, LexVariable?, object>>()
            {
                {"SetDelay", this.SetDelay  },
                {"SetMuteByName", this.SetMuteByName },
                {"SetRecordByName",  this.SetRecordByName},
                {"SetSoloByName",  this.SetSoloByName},
                {"SetSelectedByName",  this.SetSelectedByName},
                {"SetReadAutomationByName",  this.SetAutomationReadByName},
                {"SetWriteAutomationByName",  this.SetAutomationWriteByName},
                {"SetTrackVolumeByName", this.SetTrackVolumeByName },
                {"SetSelected", this.SetSelected },
                {"SetTransport", this.SetTransport },
                {"GetLocation", this.GetLocation },
                {"GetTracks", this.GetTracks },
                {"GetTransport", this.GetTransport  },
                {"GetTransportButton", this.GetTransportButton },
                {"ExecuteMidi", this.ExecuteMidi },
                {"CallScript", this.CallScript },
                {"GetTransportLocation", this.GetTransportLocation },
                {"GetTransportLocationAsNumber", this.GetTransportLocationAsNumber },
                {"SetTransportLocation", this.SetTransportLocation },
                {"GetTransportBar", this.GetTransportBar },
                {"Wait", this.Wait },
                {"SetParameter", this.SetParameter },
                {"GetParameter", this.GetParameter },
                {"Log", this.Logging },
                {"Error", this.ErrorProcessing },
                {"SaveToFile", this.SaveToFile },
                {"LoadFromFile", this.LoadFromFile }
            };
            this.serviceProvider = serviceProvider;
            this.midiService = midiService;
            this.scriptLoader = scriptLoader;
            this.scriptParameterService = scriptParameterService;
            this.scriptProjectService = scriptProjectService;
        }

        public CubaseScriptCommandCollection GetScriptCommandsInfo()
        {
            var methodInfoCollection = new CubaseScriptCommandCollection();
            var entries = this.GetType()
                .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(m => (Method: m, Attr: m.GetCustomAttribute<CubaseScriptMethodAttribute>(inherit: false)))
                .Where(x => x.Attr is not null);
            foreach (var methodInfo in entries)
            {
                if (methodInfo.Attr != null)
                {
                    methodInfoCollection.Add(new CubaseScriptCommand()
                    {
                        Name = methodInfo.Attr.Name,
                        Description = methodInfo.Attr.Description,
                        Example = methodInfo.Attr.Example
                    });
                }
            }
            return methodInfoCollection;
        }

        public object ExecuteFunction(FunctionCallExpression functionCall,
                                      Action<string> onError,
                                      Action<string> onProgress,
                                      LexVariableCollection allVariables,
                                      LexVariable? variable = null,
                                      List<string>? scriptLog = null)
        {
            this.scriptLog = scriptLog;
            this.InitialiseMidiCommands();
            this.AllVariables = allVariables;
            this.OnError = onError;
            this.OnProgress = onProgress;
            var func = this.functions.FirstOrDefault(x => x.Key.Equals(functionCall.Name, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(func.Key))
            {
                if (this.delayBetweenCommands > 0)
                {
                    this.WaitUntil(() =>
                    {
                        Thread.Sleep(this.delayBetweenCommands);
                        return true;
                    }, TimeSpan.FromMilliseconds(this.delayBetweenCommands), TimeSpan.FromMilliseconds(this.delayBetweenCommands));
                }
                ;
                this.OnProgress($"Executing function {func.Key}");
                return this.functions[func.Key](functionCall, variable);
            }
            onError?.Invoke($"Could not find function {functionCall.Name}");
            return false;
        }

        [CubaseScriptMethod("SetDelay", "Sets the default delay time (in millisecinds) between eaxh function or midi call", "SetDelay(100)")]
        public object SetDelay(FunctionCallExpression functionCall, LexVariable? variable)
        {
            if (functionCall.Arguments.Count != 1)
            {
                OnError?.Invoke("SetDelay requires one parameter. The number of milliseconds to wait between each function or midi call");
                return false;
            }
            ;

            if (functionCall.Arguments[0] is LiteralExpression litExpr)
            {
                if (litExpr.Value is int delay)
                {
                    this.delayBetweenCommands = delay;
                    return true;
                }
                else
                {
                    OnError?.Invoke($"SetDelay requires an integer parameter. The number of milliseconds to wait between each function or midi call. The parameter passed was {litExpr.Value}");
                    return false;
                }
            }
            ;
            SetVariableToTrueOrFalse(variable, false);
            return false;
        }

        [CubaseScriptMethod("SetMuteByName", "Enable/Disable Mute on The Specified Track", "var boolResult = SetMuteByName(\"Track1\",true)")]
        private object SetMuteByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.Mute, variable);
        }

        [CubaseScriptMethod("SetSelectedByName", "Select/Deselect The Specified Track", "var boolResult = SetSelectByName(\"Track1\",true)")]
        private object SetSelectedByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.Selected, variable);
        }

        [CubaseScriptMethod("SetRecordByName", "Enable/Disable Record on The Specified Track", "var boolResult = SetRecordByName(\"Track1\",true)")]
        private object SetRecordByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.Record, variable);
        }

        [CubaseScriptMethod("SetSoloByName", "Enable/Disable Solo on The Specified Track", "var boolResult = SetSoloByName(\"Track1\",true)")]
        private object SetSoloByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.Solo, variable);
        }

        [CubaseScriptMethod("SetAutomationReadByName", "Enable/Disable Read automation on The Specified Track", "var boolResult = SetAutomationReadByName(\"Track1\",true)")]
        private object SetAutomationReadByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.ReadAutomation, variable);
        }

        [CubaseScriptMethod("SetAutomationWriteByName", "Enable/Disable Write automation on The Specified Track", "var boolResult = SetAutomationWriteByName(\"Track1\",true)")]
        private object SetAutomationWriteByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            return SetTrackStateTypesByName(functionCall, TrackUpdateValueType.ReadAutomation, variable);
        }


        [CubaseScriptMethod("SetTrackVolumeByName", "Sets the volume of a track by name", "var boolResult = SetTrackVolumeByName(\"Track1\",value")]

        private object SetTrackVolumeByName(FunctionCallExpression functionCall, LexVariable? variable)
        {
            if (functionCall.Arguments.Count < 2)
            {
                OnError("SetTrackVolumeByName requires two parameters. The track name and new volume value");
                SetVariableToTrueOrFalse(variable, false);
                return false;
            }
            var trackName = this.GetFunctionArgumentAsString(functionCall, 0);
            var trackVolumeObj = this.GetFunctionArgumentAsObject(functionCall, 1);

            if (trackVolumeObj != null)
            {

                if (!double.TryParse(trackVolumeObj.ToString(), out var trackVolume))
                {
                    OnError($"The value of the volume {trackVolumeObj.ToString()} for track {trackName} is invalid");
                    SetVariableToTrueOrFalse(variable, false);
                    return false;
                }
                var track = this.midiService.TrackCollection.GetTrackByName(trackName);

                if (track == null)
                {
                    OnError($"Track {trackName} does not exist");
                    SetVariableToTrueOrFalse(variable, false);
                    return false;
                }

                this.midiService.SendSysExMessage<UpdateTrack>(Models.MidiCommand.UpdateTrack,
                    new UpdateTrack()
                    {
                        Id = track.Id,
                        ValueDouble = trackVolume,
                        TrackValueType = TrackUpdateValueType.Volume
                    });
                WaitUntil(() =>
                {
                    var checkTrack = this.midiService.TrackCollection.GetTrackById(track.Id);
                    if (checkTrack == null)
                    {
                        OnError("Track no longer exists");
                        SetVariableToTrueOrFalse(variable, false);
                        return true;
                    }
                    else
                    {
                        return checkTrack.Volume.Equals(trackVolume);
                    }
                }, TimeSpan.FromSeconds(5));
            }
            else
            {
                OnError("Supplied track volume is not a double");
                return false;
            }
            return true;
        }


        [CubaseScriptMethod("SetParameter", "Sets global parameters. either name/value pairs or existing script variables", "SetParameter(variable) or SetParameter(name, value)")]
        private object SetParameter(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var currentName = string.Empty;
            foreach (var funcArg in functionCall.Arguments)
            {
                if (funcArg is VariableExpression varExpr)
                {
                    var lexVariable = this.AllVariables.GetVariableByName(varExpr.Name);
                    if (lexVariable == null)
                    {
                        OnError($"Cannot find variable {varExpr.Name}. Is it defined in the script?");
                        return false;
                    }
                    this.scriptParameterService.AddParameter(lexVariable.Name, lexVariable.Value);
                }
                if (funcArg is LiteralExpression varLit)
                {
                    if (string.IsNullOrEmpty(currentName))
                    {
                        currentName = varLit.Value.ToString();
                    }
                    else
                    {
                        this.scriptParameterService.AddParameter(currentName, varLit.Value);
                        currentName = string.Empty;
                    }
                }
            }
            return true;
        }

        [CubaseScriptMethod("GetParameter", "Gets a global parameter and assigns it to the var associated with the call", "var newvariable = GetParameter(\"variablename\")")]
        private object GetParameter(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);

            if (args.Count > 1)
            {
                OnError.Invoke("Can only get one variable at a time!");
                return false;
            }

            if (variable == null)
            {
                OnError.Invoke($"You must assign GetParameter to a vaiable (var xxx = GetParameter('nameofparameter')");
                return false;
            }

            var varName = args.First();

            var lexVariable = this.scriptParameterService.GetParameter(varName);
            // if no variable set .. default to false
            if (lexVariable == null)
            {
                variable.Value = false;
                variable.ValueType = typeof(bool).ToString();
            }
            else
            {
                variable.Value = lexVariable.Value;
                variable.ValueType = lexVariable.ValueType;
            }
            return variable.Value;
        }

        [CubaseScriptMethod("GetTransport", "Returns the current Transport Model for all Transport buttons (Play, Stop, PunchIn, PunchOut etc)", "var buttons = GetTransport()")]
        private object GetTransport(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            if (args.Count != 0)
            {
                this.OnError.Invoke("GetTransport does not Accept any parameters (did you mean to call GetTransportButton)");
                return false;
            }
            if (variable != null)
            {
                variable.Value = this.midiService.TransportModel;
                variable.ValueType = typeof(TransportModel).ToString();
            }
            return this.midiService.TransportModel;
        }

        [CubaseScriptMethod("GetTransportButton", "Gets the status of a transport button (true/false) (Play, Stop, PunchIn, PunchOut etc)", "var buttonState = GetTransportButton(\"Play\")")]
        private object GetTransportButton(FunctionCallExpression functionCall, LexVariable? variable)
        {

            var args = this.GetFunctionArgumentsAsString(functionCall);
            if (args.Count != 1)
            {
                SetVariableToTrueOrFalse(variable, false);
                this.OnError.Invoke("GetTransportButton requires 1 parameter. (Play, Stop, Record, Cycle, PunchIn, PunchOut");
                return false;
            }
            var state = false;

            switch (args.First().ToLower())
            {
                case "stop":
                case "play":
                    state = this.midiService.TransportModel.Play;
                    break;
                case "punchin":
                    state = this.midiService.TransportModel.PunchIn;
                    break;
                case "punchout":
                    state = this.midiService.TransportModel.PunchOut;
                    break;
                case "record":
                    state = this.midiService.TransportModel.Record;
                    break;
                case "cycle":
                    state = this.midiService.TransportModel.Record;
                    break;
            }
            AddLog($"Get Transport {args.First()} Value is {state}", "GetTransport");
            SetVariableToTrueOrFalse(variable, state);
            return state;
        }

        [CubaseScriptMethod("GetTracks", "Gets a List<Track> of existing tracks", "var tracks = GetTracks()")]
        private object GetTracks(FunctionCallExpression functionCall, LexVariable? variable)
        {
            if (variable != null)
            {
                variable.Value = this.midiService.TrackCollection;
                variable.ValueType = typeof(List<Track>).ToString();
            }
            return this.midiService.TrackCollection;
        }

        [CubaseScriptMethod("SetTransport", "Set a transport button (Play, Stop, PunchIn, PunchOut etc) to true (on) or false (off) ", "var boolResult = SetTransport(\"Play\",true)")]
        private object SetTransport(FunctionCallExpression functionCall, LexVariable? variable)
        {

            var args = this.GetFunctionArgumentsAsString(functionCall);
            if (args.Count < 2)
            {
                SetVariableToTrueOrFalse(variable, false);
                this.OnError.Invoke("SetTransport requires two parameters. The action and true or false  ");
                return false;
            }
            var transportActionType = args[0].ToTransportValueType();
            var transportValueType = args[1].ToBooleanInt();

            AddLog($"Transport {args[0]} {args[1]}", "SetTransport");

            // only change it if it's different - unless it's stop !! 
            if (this.midiService.TransportModel.GetTransportValueFromTransportValueType(transportActionType) != transportValueType || transportActionType == TransportUpdateValueType.Stop)
            {
                this.midiService.SendSysExMessage(MidiCommand.UpdateTransport, new UpdateTransport() { TransportValueType = transportActionType, Value = transportValueType });
                var state = this.WaitUntil(() =>
                {
                    switch (transportActionType)
                    {
                        case TransportUpdateValueType.Play:
                            return this.midiService.TransportModel.Play == transportValueType.IntToBool();
                        case TransportUpdateValueType.Stop:
                            // stop is a special case.. check play is false !
                            return this.midiService.TransportModel.Play == false;
                        case TransportUpdateValueType.Record:
                            return this.midiService.TransportModel.Record == transportValueType.IntToBool();
                        case TransportUpdateValueType.Cycle:
                            return this.midiService.TransportModel.Cycle == transportValueType.IntToBool();
                        case TransportUpdateValueType.PunchIn:
                            return this.midiService.TransportModel.PunchIn == transportValueType.IntToBool();
                        case TransportUpdateValueType.PunchOut:
                            return this.midiService.TransportModel.PunchOut == transportValueType.IntToBool();

                        default:
                            return false;
                    }
                }, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(100));
                AddLog($"Result {state}", "SetTransport");
                if (!state)
                {
                    SetVariableToTrueOrFalse(variable, false);
                    this.OnError.Invoke($"Could NOT set {args[0]} value to {args[1]}. The operation timed out");
                    return false;
                }


            }
            else
            {
                AddLog($"The state of {transportActionType} is already set to {transportValueType}", "SetTransport");
            }

            SetVariableToTrueOrFalse(variable, true);
            return true;
        }

        [CubaseScriptMethod("SetSelected", "Sets an action (Mute, Solo, Record) to on/off on ALL selected tracks", "var boolResult = SetSelected(\"Record\",true)")]
        private object SetSelected(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var selectedTracks = this.midiService.TrackCollection.GetSelectedTracks();
            if (selectedTracks.Count() == 0)
            {
                SetVariableToTrueOrFalse(variable, false);
                this.OnError.Invoke("There are no selected tracks");
                return false;
            }
            var args = this.GetFunctionArgumentsAsString(functionCall);

            if (args.Count < 2)
            {
                SetVariableToTrueOrFalse(variable, false);
                this.OnError.Invoke("SetSelected requires two parameters. The action and true or false  ");
                return false;
            }

            var trackActionType = args[0].ToTrackValueType();
            var trackValueType = args[1].ToBooleanInt();
            AddLog($"{args[0]} {args[1]}", "SetSelected");
            if (trackActionType == TrackUpdateValueType.Unknown)
            {
                SetVariableToTrueOrFalse(variable, false);
                this.OnError.Invoke($"{args[0]} is NOT a valid action on the track");
                return false;
            }

            foreach (var track in selectedTracks)
            {
                try
                {
                    // if it's already set - leave it 
                    if (track.GetTrackValueFromTrackValueType(trackActionType) != trackValueType)
                    {
                        var state = UpdateTrack(trackActionType, track.Id, trackValueType, true);
                        if (!state)
                        {
                            SetVariableToTrueOrFalse(variable, false);
                            this.OnError($"Could not set {args[0]} on track {track.Name}");
                            return state;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SetVariableToTrueOrFalse(variable, false);
                    this.OnError($"Could not set {args[0]} on track {track.Name}. {ex.Message}");
                    return false;
                }
            }
            SetVariableToTrueOrFalse(variable, true);
            return true;
        }

        [CubaseScriptMethod("CallScript", "Executes another script specified in the parameter - this is a blocking call", "var boolResult = CallScript(\"ScriptName\")")]
        private object CallScript(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var scriptParameters = this.GetFunctionArgumentsAsString(functionCall);
            if (scriptParameters.Count == 0 || scriptParameters.Count > 1)
            {
                OnError("CallScript only takes 1 parameter. The name of the script!");
                return false;
            }
            AddLog($"Calling script {scriptParameters.First()}", "CallScript");
            var statements = this.scriptLoader.LoadScriptFromScriptName(scriptParameters.First(), OnError, (dummy) => { }, out ScriptInfo? scriptInfo);
            if (statements != null)
            {
                // not sure if this will work because i am calling it recursively !
                var scriptinterpreter = this.serviceProvider.GetService<IMacroIntepreter>();
                return scriptinterpreter?.ProcessStatements(statements, OnError, (dummy) => { }, scriptInfo);
            }
            return false;
        }

        [CubaseScriptMethod("ExecuteMidi", "Executes one or more Midi commands. The second parameter is the number of times to execute the command ", "var boolResult = ExecuteMidi(\"Cursor Back 1 Bar\",4)")]
        private object ExecuteMidi(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var midiCommandParameters = this.GetFunctionArgumentsAsString(functionCall);
            var iterationCount = 1;
            if (midiCommandParameters.Count == 2)
            {
                var haveCount = int.TryParse(midiCommandParameters.Last(), out iterationCount);
                if (haveCount)
                {
                    midiCommandParameters = new List<string> { midiCommandParameters.First() };
                }
            }
            AddLog($"Run midi {string.Join(" ,", midiCommandParameters.ToArray())}", "ExecuteMidi");
            for (int i = 0; i < iterationCount; i++)
            {
                foreach (var midiCommandName in midiCommandParameters)
                {
                    var midiCommand = this.midiCommands.GetByCategoryAndName(CubaseMacroConstants.Midi, midiCommandName);
                    if (midiCommand == null)
                    {
                        SetVariableToTrueOrFalse(variable, false);
                        this.OnError.Invoke($"Cannot execute Midi Command {midiCommandName}");
                        return false;
                    }
                    // set up confirmation handler 
                    var commandHandled = false;
                    this.midiService.OnMidiResponse = (midiResponse) =>
                    {
                        if (midiResponse.Name == midiCommand.Name) // maybe should check not and channel ?
                        {
                            commandHandled = true;
                        }
                    };
                    var result = this.midiService.SendMidiMessage(midiCommand, this.OnError);
                    if (!result)
                    {
                        SetVariableToTrueOrFalse(variable, false);
                        return false;
                    }
                    var responseResult = this.WaitUntil(() =>
                    {
                        return commandHandled;
                    }, TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(50));

                    if (!responseResult)
                    {
                        this.OnError.Invoke($"Did NOT receive a response from the midi command. {midiCommand.Name} within the 30 second response threshold");
                        SetVariableToTrueOrFalse(variable, false);
                        return false;
                    }
                    AddLog($"Response {responseResult}", "ExecuteMidi");
                }
            }
            SetVariableToTrueOrFalse(variable, true);
            return true;
        }

        [CubaseScriptMethod("GetTransportBar", "Gets the current transport bar (as int)", "var currentTransportBar = GetTransportBar()")]
        public object GetTransportBar(FunctionCallExpression functionCall, LexVariable? variable)
        {
            this.EnsureTransportMonitoring();
            return this.midiService.TransportLocation.BarBeatTime;
        }

        [CubaseScriptMethod("SetTransportLocation", "Sets the transport location from the string specified", "var locationSet = SetTransportLocation(locationAsString)")]
        public object SetTransportLocation(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            if (args.Count < 1 || args.Count > 1)
            {
                OnError.Invoke("SetTransportlocation only accepts one string parameter. The target location.");
                return false;
            }

            // get current location 
            var currentLocation = this.midiService.TransportLocation.LocationString;
            var newLocation = args.First();

            if (currentLocation.Equals(newLocation))
            {
                var eMsg = $"target location {newLocation} and current location {currentLocation} are the same!";
                AddLog(eMsg, "SetTransportLocation");
                OnError.Invoke(eMsg);
                return false;
            }

            AddLog($"Setting transport location to {args.First()} from {currentLocation}", "SetTransportLocation");

            this.midiService.SendSysExMessage<TransportLocationUpdate>(MidiCommand.SetTransportLocation, new TransportLocationUpdate() { Location = args.First() });
            var result = WaitUntil(() =>
            {
                return currentLocation != this.midiService.TransportLocation.LocationString;
            }, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(50));

            SetVariableToTrueOrFalse(variable, result);
            return true;
        }

        [CubaseScriptMethod("GetLocation", "Gets the current transport location (TransportLocation object)", "var currentTransportLocation = GetLocation()")]
        public object GetLocation(FunctionCallExpression functionCall, LexVariable? variable)
        {
            this.EnsureTransportMonitoring();
            var location = this.midiService.TransportLocation;
            if (variable != null)
            {
                variable.Value = location;
                variable.ValueType = typeof(TransportLocationCollection).ToString();
            }
            return location;
        }

        [CubaseScriptMethod("GetTransportLocation", "Gets the current transport location (as a string)", "var currentTransportLocation = GetTransportLocation()")]
        public string GetTransportLocation(FunctionCallExpression functionCall, LexVariable? variable)
        {
            this.EnsureTransportMonitoring();
            var location = this.midiService.TransportLocation.LocationString;
            AddLog($"Location: {location} ", "GetTransportLocation");
            if (variable != null)
            {
                variable.Value = location;
                variable.ValueType = typeof(string).ToString();
            }
            return location;
        }

        [CubaseScriptMethod("GetTransportLocationAsNumber", "Gets the current transport location (as a double)", "var currentTransportLocationDouble = GetTransportLocationAsNumber()")]

        public object GetTransportLocationAsNumber(FunctionCallExpression functionCall, LexVariable? variable)
        {
            this.EnsureTransportMonitoring();
            var location = this.midiService.TransportLocation.LocationString;
            var locationBits = location.Split('.', StringSplitOptions.TrimEntries);
            var thousants = double.Parse(locationBits[0]) * 1000;
            var hundreds = double.Parse(locationBits[1]) * 100;
            var tens = double.Parse(locationBits[2]) * 10;
            var extra = double.Parse(locationBits[3]);
            var asNumber = thousants + hundreds + tens + extra;
            AddLog($"Location: {location} as number {asNumber} ", "GetTransportLocationAsNumber");
            if (variable != null)
            {
                variable.Value = asNumber;
                variable.ValueType = typeof(double).ToString();
            }
            return asNumber;
        }

        private void EnsureTransportMonitoring()
        {
            if (!this.midiService.MonitoringTransport)
            {
                this.midiService.StartTransportMonitoring();
                WaitUntil(() =>
                {
                    return this.midiService.TransportLocation != null && !string.IsNullOrEmpty(this.midiService.TransportLocation.LocationString);
                }, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(50));
            }
        }

        [CubaseScriptMethod("Wait", "Waits the specified number of Milliseconds. this is a non-blocking call", "Wait(2)")]
        public object Wait(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            if (args.Count < 1 || args.Count > 1)
            {
                OnError?.Invoke("The Wait function only accepts on argument - which is the number of milliseconds to wait");
                return false;
            }
            var isnumeric = int.TryParse(args.First(), out var millisecondsToWait);
            if (!isnumeric)
            {
                OnError.Invoke($"The primary parameter should be the number of seconds to wait. the parameter passed is {args.First()}");
            }
            AddLog($"Waiting {millisecondsToWait}", "Wait");
            this.WaitUntil(() =>
            {
                Thread.Sleep(millisecondsToWait);
                return true;
            }, TimeSpan.FromMilliseconds(millisecondsToWait), TimeSpan.FromMilliseconds(millisecondsToWait));
            return true;
        }

        [CubaseScriptMethod("Log", "Logs the expressions to the current system log", "Log(\"some text\"")]
        public object Logging(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            var logText = string.Join(' ', args.ToArray());
            this.AddLog(logText, "FromScript");
            this.LogScript(logText);
            SetVariableToTrueOrFalse(variable, true);
            return true;
        }

        [CubaseScriptMethod("Error", "Logs an error for the consuming UI", "Error(\"some text\"")]
        public object ErrorProcessing(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var args = this.GetFunctionArgumentsAsString(functionCall);
            var logText = string.Join(' ', args.ToArray());
            this.LogScript(logText);
            this.OnError?.Invoke(logText);
            SetVariableToTrueOrFalse(variable, true);
            return true;
        }

        [CubaseScriptMethod("LoadFromFile", "Loads an object from a json file. if the second parameter (type) is specified it is a .net class", "LoadFromFile(\"fileName\", type")]
        public object LoadFromFile(FunctionCallExpression functionCall, LexVariable? variable)
        {
            if (functionCall.Arguments.Count < 1)
            {
                OnError("LoadFromFile takes 2 parameters - the filename to load and the type to deserialise IF it is a .net class");
                return null;
            }

            var loadFileName = this.GetFunctionArgumentAsString(functionCall, 0);

            loadFileName = Path.HasExtension(loadFileName) ? loadFileName : $"{loadFileName.Trim()}.json";
            if (!Path.IsPathFullyQualified(loadFileName))
            {
                var currentProjectDataPath = this.scriptProjectService.GetCubaseProjectScriptDataPath();
                if (string.IsNullOrEmpty(currentProjectDataPath))
                {
                    currentProjectDataPath = this.scriptProjectService.GetScriptDataPath();
                    if (string.IsNullOrEmpty(currentProjectDataPath))
                    {
                        OnError("Cannot save the object to either the project script data path OR the script data path");
                    }
                }
                loadFileName = Path.Combine(currentProjectDataPath, loadFileName);
            }
            try
            {
                object result = null;
                var asJsonText = File.ReadAllText(loadFileName);
                if (functionCall.Arguments.Count == 1)
                {
                    result = GetJsonObject(asJsonText);
                }
                else
                {
                    result = GetDotNetObject(asJsonText);
                }
                variable?.Value = result;
                variable?.ValueType = result?.GetType().ToString();
                return result;
            }
            catch (Exception ex)
            {
                OnError($"Could not load {loadFileName} {ex.Message}");
                return null;
            }

            object? GetJsonObject(string asJsonText)
            {
                return ConvertFromJson(JsonNode.Parse(asJsonText));
            }

            object? GetDotNetObject(string asJsonText)
            {
                if (functionCall.Arguments.Count == 2)
                {
                    var targetType = this.GetFunctionArgumentAsObject(functionCall, 1);
                    if (targetType != null)
                    {
                        return JsonSerializer.Deserialize(asJsonText, targetType.GetType());
                    }
                }
                throw new Exception("Invalid number of parameters passed to LoadFromFile");
            }
        }

        private object? ConvertFromJson(JsonNode? node)
        {
            if (node == null)
                return null;

            if (node is JsonArray array)
            {
                var result = new ScriptList();

                foreach (var item in array)
                    result.Add(ConvertFromJson(item));

                return result;
            }

            if (node is JsonObject jsonObject)
            {
                // Is this a serialised ScriptObject?
                if (jsonObject.ContainsKey("ClassName") &&
                    jsonObject.ContainsKey("Properties"))
                {
                    var className = jsonObject["ClassName"]?.GetValue<string>();

                    var scriptObject = new ScriptObject(className!);

                    var properties = jsonObject["Properties"]?.AsObject();

                    if (properties != null)
                    {
                        foreach (var property in properties)
                        {
                            scriptObject.Properties[property.Key] =
                                ConvertFromJson(property.Value);
                        }
                    }

                    return scriptObject;
                }

                // Ordinary JSON object
                var dictionary = new Dictionary<string, object?>(
                    StringComparer.OrdinalIgnoreCase);

                foreach (var property in jsonObject)
                {
                    dictionary[property.Key] =
                        ConvertFromJson(property.Value);
                }

                return dictionary;
            }

            if (node is JsonValue value)
            {
                if (value.TryGetValue<string>(out var text))
                    return text;

                if (value.TryGetValue<bool>(out var boolean))
                    return boolean;

                if (value.TryGetValue<long>(out var integer))
                    return integer;

                if (value.TryGetValue<double>(out var number))
                    return number;
            }

            return node.ToJsonString();
        }

        [CubaseScriptMethod("SaveToFile", "Saves an object to a json file", "SaveToFile(obj,\"fileName\"")]
        public object SaveToFile(FunctionCallExpression functionCall, LexVariable? variable)
        {
            var saveObj = this.GetFunctionArgumentAsObject(functionCall, 0);
            if (saveObj != null)
            {
                var saveFileName = this.GetFunctionArgumentAsString(functionCall, 1);
                if (saveFileName != null)
                {
                    saveFileName = Path.HasExtension(saveFileName) ? saveFileName : $"{saveFileName.Trim()}.json";

                    if (!Path.IsPathFullyQualified(saveFileName))
                    {
                        var currentProjectDataPath = this.scriptProjectService.GetCubaseProjectScriptDataPath();
                        if (string.IsNullOrEmpty(currentProjectDataPath))
                        {
                            currentProjectDataPath = this.scriptProjectService.GetScriptDataPath();
                            if (string.IsNullOrEmpty(currentProjectDataPath))
                            {
                                OnError("Cannot save the object to either the project script data path OR the script data path");
                            }
                        }
                        saveFileName = Path.Combine(currentProjectDataPath, saveFileName);
                    }
                    try
                    {
                        var objAsJson = JsonSerializer.Serialize(saveObj, new JsonSerializerOptions() { WriteIndented = true });
                        File.WriteAllText(saveFileName, objAsJson);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        OnError($"Could not save {saveFileName} {ex.Message}");
                        return false;
                    }
                }
            }
            this.OnError($"Either the object or filename are incorrect");
            SetVariableToTrueOrFalse(variable, false);
            return false;
        }

        private void LogScript(string msg)
        {
            if (this.scriptLog != null)
            {
                this.scriptLog.Add($"{DateTime.Now.TimeOfDay.ToString()} SCRIPTLOG - {msg}");
            }
        }


        private void InitialiseMidiCommands()
        {
            if (!midiInitialised)
            {
                var allMidiCommands = new CubaseKeyCommandParser().Parse();
                this.midiCommands = allMidiCommands.GetFilteredBy(CubaseMacroConstants.Midi);
                midiInitialised = true;
            }
        }

        private bool SetTrackStateTypesByName(FunctionCallExpression functionCall, TrackUpdateValueType valueType, LexVariable? variable)
        {
            if (functionCall.Arguments.Count != 2)
            {
                OnError($"{valueType.ToString()} requires two parameters. Track name and state (true,false)");
                return this.SetVariableToTrueOrFalse(variable, false);
            }

            var trackName = GetFunctionArgumentAsString(functionCall, 0);
            var trackState = GetFunctionArgumentAsObject(functionCall, 1);
            if (bool.TryParse(trackState.ToString(), out bool trueFalse))
            {
                var currentTrack = this.midiService.TrackCollection.GetTrackByName(trackName);
                if (currentTrack == null)
                {
                    OnError($"track {trackName} does not exist in cubase");
                    return this.SetVariableToTrueOrFalse(variable, false);
                }
                var state = this.UpdateTrack(valueType, currentTrack.Id, trueFalse ? 1 : 0, true);
                return this.SetVariableToTrueOrFalse(variable, state);
            }
            else
            {
                OnError($"{valueType.ToString()} is not true/false");
                return this.SetVariableToTrueOrFalse(variable, false);
            }


        }

        private bool SetVariableToTrueOrFalse(LexVariable? variable, bool trueOrFalse)
        {
            if (variable != null)
            {
                variable.Value = trueOrFalse;
                variable.ValueType = typeof(bool).ToString();
            }
            return trueOrFalse;
        }

        private bool UpdateTrack(TrackUpdateValueType valueType, string id, int value, bool checkForUpdate = false)
        {

            var asBoolValue = value == 0 ? false : true;

            this.midiService.SendSysExMessage<UpdateTrack>(Models.MidiCommand.UpdateTrack,
            new UpdateTrack()
            {
                Id = id,
                Value = value,
                TrackValueType = valueType
            });
            if (checkForUpdate)
            {
                return this.WaitUntil(() =>
                {
                    var track = this.midiService.TrackCollection.GetTrackById(id);
                    if (track != null)
                    {
                        switch (valueType)
                        {
                            case TrackUpdateValueType.Record:
                                return track.RecordEnable == asBoolValue;
                            case TrackUpdateValueType.Mute:
                                return track.Mute == asBoolValue;
                            case TrackUpdateValueType.Solo:
                                return track.Solo == asBoolValue;
                            case TrackUpdateValueType.Selected:
                                return track.Selected == asBoolValue;
                            case TrackUpdateValueType.ReadAutomation:
                                return track.ReadAutomation == asBoolValue;
                            case TrackUpdateValueType.WriteAutomation:
                                return track.WriteAutomation == asBoolValue;
                            default:
                                return false;
                        }
                    }
                    else
                    {
                        throw new Exception($"Track with id {id} does not exist");
                    }
                }, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(100));
            }
            else
            {
                return true;
            }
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

        private string? GetFunctionArgumentAsString(FunctionCallExpression functionCallExpression, int index)
        {
            if (functionCallExpression?.Arguments == null)
            {
                return null;
            }

            var expression = functionCallExpression.Arguments[index];

            if (expression is LiteralExpression varLit)
            {
                return (varLit.Value?.ToString() ?? null);
            }
            if (expression is VariableExpression varVariable)
            {
                var lexVar = this.AllVariables.GetVariableByName(varVariable.Name);
                return (lexVar.Value?.ToString() ?? null);
            }
            return null;
        }

        private object? GetFunctionArgumentAsObject(FunctionCallExpression functionCallExpression, int index)
        {
            if (functionCallExpression?.Arguments == null)
            {
                return null;
            }

            var expression = functionCallExpression.Arguments[index];

            if (expression is VariableExpression varVariable)
            {
                var lexVar = this.AllVariables.GetVariableByName(varVariable.Name);
                return lexVar?.Value;
            }
            if (expression is LiteralExpression varVariableLit)
            {

                return varVariableLit.Value;
            }
            return null;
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

        private void AddLog(string message, string? methodName = null)
        {
            this.logger.LogInformation($"{methodName} {message}");
        }

        public CubaseKeyCommandCollection GetMidiCommands()
        {
            this.InitialiseMidiCommands();
            return this.midiCommands;
        }
    }
}
