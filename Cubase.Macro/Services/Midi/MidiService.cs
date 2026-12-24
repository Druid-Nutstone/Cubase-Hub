using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
using Cubase.Macro.Services.ConditionalMacros;
using Cubase.Macro.Services.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace Cubase.Macro.Services.Midi
{
    public class MidiService : IMidiService, IDisposable
    {
        private readonly ILogger<MidiService> logger;
        private readonly IServiceProvider serviceProvider;
        private IConfigurationService configurationService;

        private IConditionalMacroService conditionalMacroService;

        private NutstoneDriver? midiDriver;

        private readonly BlockingCollection<byte[]> messageQueue = new();
        private CancellationTokenSource? cancellationTokenSource;
        private Task? workerTask;


        private CueLevelCollection cueLevels = new CueLevelCollection();

        private TrackCollection tracks = new TrackCollection();

        private TransportLocationCollection transportLocation = new TransportLocationCollection();

        private bool disposed;

        private bool inGettingCueLevels = false;

        private bool monitoringTransport = false;

        private System.Timers.Timer cueTimer = new();

        public Action<bool>? OnCommandComplete { get; set; }
        public Action? OnReadyReceived { get; set; }

        public List<Action> GetCueLevelsEndCallbacks { get; } = new List<Action>();

        public List<Action> UpdatedCueLevelsEndCallbacks { get; } = new List<Action>();

        private List<Action<bool>> registeredTransportCallbacks { get; set; } = new List<Action<bool>>();

        private List<Action<CubasePluginSlotCollection>> registeredPluginSlotCallBacks = new List<Action<CubasePluginSlotCollection>>();

        private List<Action<CubasePluginParameterCollection>> registeredPluginParameterCallBacks = new List<Action<CubasePluginParameterCollection>>();

        private List<Action<CubasePluginDetailCollection>> registeredPluginDetailCallBacks = new List<Action<CubasePluginDetailCollection>>();

        private List<Action<TrackCollection>> registeredTracksCompleteCallBacks = new List<Action<TrackCollection>>();

        private List<Action> registeredPluginParameterCompleteCallBacks = new List<Action>();

        private List<Action> registeredPluginDetailsCompleteCallBack = new List<Action>();

        private List<Action> registeredSlotsCompleteCallBack = new List<Action>();

        public bool MonitoringTransport { get { return monitoringTransport; } }

        public Action<CubaseMidiResponse> OnMidiResponse { get; set; }

        public bool ReadyReceived { get; private set; }

        public bool Initialised { get; private set; }

        public CueLevelCollection CueCollection => this.cueLevels ?? new CueLevelCollection();

        public TrackCollection TrackCollection => this.tracks ?? new TrackCollection();

        public TransportLocationCollection TransportLocation => this.transportLocation ?? new TransportLocationCollection();

        public CubaseMidiResponseCollection ButtonStates => this.buttonsStates ?? new CubaseMidiResponseCollection();

        private TransportModel transportModel = new TransportModel();

        private CubaseMidiResponseCollection buttonsStates = new CubaseMidiResponseCollection();

        public TransportModel TransportModel => this.transportModel;

        public Action? OnShutDown { get; set; }

        private bool _volumeChanging = false;

        public bool VolumeChanging
        {
            get { return _volumeChanging; }
            set { _volumeChanging = value; }
        }

        public MidiService(
            ILogger<MidiService> logger,
            IServiceProvider serviceProvider)
        {
            this.logger = logger;
            this.serviceProvider = serviceProvider;
            this.configurationService = this.serviceProvider.GetService<IConfigurationService>();
            this.conditionalMacroService = this.serviceProvider.GetService<IConditionalMacroService>();
            cueTimer.Elapsed += CueTimer_Elapsed;
            cueTimer.Interval = 1500;
        }


        private void CueTimer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            if (this.cueLevels.HaveAtLeastOneChange && !inGettingCueLevels && !this.VolumeChanging)
            {
                this.HandleCueLevelsUpdated();
            }
        }

        public void Initialise()
        {
            logger.LogInformation("Initialising Nutstone MIDI...");

            midiDriver = new NutstoneDriver("Nutstone");
            midiDriver.MidiMessageReceived += MidiDriver_MidiMessageReceived;

            cancellationTokenSource = new CancellationTokenSource();

            workerTask = Task.Run(() =>
                ProcessMessages(cancellationTokenSource.Token),
                cancellationTokenSource.Token);
            this.Initialised = true;
        }

        public bool SendMidiMessage(CubaseKeyCommand cubaseMidiCommand, Action<string> onError)
        {
            try
            {
                if (cubaseMidiCommand.IsConditional)
                {
                    var actualCommand = SendMidiConditional(cubaseMidiCommand, onError);
                    if (actualCommand != null)
                    {
                        return this.SendMidiMessage(actualCommand, onError);
                    }
                    return false;
                }
                else
                {
                    logger.LogInformation($"Sending Midi {cubaseMidiCommand.Name} Ch:{cubaseMidiCommand.Channel} Note:{cubaseMidiCommand.Note}");
                    midiDriver?.SendNoteOn(
                        cubaseMidiCommand.Channel,
                        cubaseMidiCommand.Note,
                        127);
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send MIDI note.");
                return false;
            }
        }

        public void SendSysExMessage<T>(MidiCommand command, T request)
        {
            try
            {
                midiDriver?.SendMessage(command, request);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send SysEx message.");
            }
        }

        public void VerifyDriver()
        {
            ReadyReceived = false;
            SendSysExMessage(MidiCommand.Ready, "{}");
        }

        public void RestartMidi()
        {
            midiDriver?.RestartPort();
        }

        private CubaseKeyCommand SendMidiConditional(CubaseKeyCommand cubaseMidiCommand, Action<string> onError)
        {
            return this.conditionalMacroService.ExecuteConditionalMacro(cubaseMidiCommand, onError);
        }

        private void MidiDriver_MidiMessageReceived(byte[] message)
        {
            if (!messageQueue.IsAddingCompleted)
            {
                messageQueue.Add(message);
            }
        }

        private void ProcessMessages(CancellationToken token)
        {
            try
            {
                foreach (var message in messageQueue.GetConsumingEnumerable(token))
                {
                    try
                    {
                        HandleMidiMessage(message);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error processing MIDI message.");
                    }
                }
            }
            catch (OperationCanceledException e)
            {
                logger.LogInformation($"MIDI worker stopped. {e.Message}");
            }
        }

        private void HandleMidiMessage(byte[] message)
        {
            if (message.Length < 3)
                return;

            if (message[0] != 0xF0 || message[1] != 0x7D)
                return;

            int endIndex = Array.IndexOf(message, (byte)0xF7);

            if (endIndex == -1)
                return;

            List<byte> content = new();

            for (int i = 2; i < endIndex; i++)
            {
                content.Add((byte)(message[i] & 0x7F));
            }

            int separatorIndex = content.IndexOf(0x00);

            if (separatorIndex == -1)
                return;

            string command =
                Encoding.ASCII.GetString(content.Take(separatorIndex).ToArray());

            string payload =
                Encoding.ASCII.GetString(content.Skip(separatorIndex + 1).ToArray());

            if (command != "ChannelChange" && command != "TransportUpdate" && command != "LocationChanged")
            {
                logger.LogInformation("Received MIDI Command: {Command}", command);
            }
            ProcessCommand(command, payload);
        }

        private void ProcessCommand(string command, string payload)
        {
            switch (command.ToLowerInvariant())
            {
                case var _ when command.Equals(MidiCommand.Ready.ToString(), StringComparison.OrdinalIgnoreCase):
                    HandleReady();
                    break;
                case var _ when command.Equals(MidiCommand.TrackUpdate.ToString(), StringComparison.OrdinalIgnoreCase):
                    var trackBits = JsonSerializer.Deserialize<TrackCollection>(payload);
                    this.tracks.AddRange(trackBits);
                    break;
                case var _ when command.Equals(MidiCommand.TrackComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    HandleTracksComplete();
                    break;
                case var _ when command.Equals(MidiCommand.ShutDown.ToString(), StringComparison.OrdinalIgnoreCase):
                    HandleShutDown();
                    break;
                case var _ when command.Equals(MidiCommand.CommandComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    OnCommandComplete?.Invoke(true);
                    break;
                case var _ when command.Equals(MidiCommand.CueLevelChange.ToString(), StringComparison.OrdinalIgnoreCase):
                    var cueResponse = JsonSerializer.Deserialize<CueLevelChange>(payload);
                    this.HandleCueLevelChange(cueResponse);
                    break;
                case var _ when command.Equals(MidiCommand.ChannelChange.ToString(), StringComparison.OrdinalIgnoreCase):
                    var trackResponse = JsonSerializer.Deserialize<Track>(payload);
                    this.HandleChannelChange(trackResponse);
                    break;
                case var _ when command.Equals(MidiCommand.GetCueLevelsComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.HandleCueLevelsUpdated();
                    break;
                case var _ when command.Equals(MidiCommand.LocationChanged.ToString(), StringComparison.OrdinalIgnoreCase):
                    var trackLocation = JsonSerializer.Deserialize<TransportLocaton>(payload);
                    this.HandleLocationChange(trackLocation);
                    break;
                case var _ when command.Equals(MidiCommand.TrackDeleted.ToString(), StringComparison.OrdinalIgnoreCase):
                    var trackDeletedResponse = JsonSerializer.Deserialize<TrackDeletedCommand>(payload);
                    if (trackDeletedResponse != null)
                    {
                        this.cueLevels.TrackDeleted(trackDeletedResponse);
                    }
                    break;
                case var _ when command.Equals(MidiCommand.Reload.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.ReloadScripts();
                    break;
                case var _ when command.Equals(MidiCommand.UpdateCueLevelComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    foreach (var callback in UpdatedCueLevelsEndCallbacks)
                    {
                        try
                        {
                            callback.Invoke();
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Error invoking UpdateCueLevelsEnd callback.");
                        }
                    }
                    break;
                case var _ when command.Equals(MidiCommand.CommandValueChanged.ToString(), StringComparison.OrdinalIgnoreCase):
                    try
                    {
                        var midiResponse = JsonSerializer.Deserialize<CubaseMidiResponse>(payload);
                        this.buttonsStates.AddResponse(midiResponse);
                        OnMidiResponse?.Invoke(midiResponse);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, $"Error deserialising CommandValueChanged");
                    }
                    break;
                // Transport
                case var _ when command.Equals(MidiCommand.TransportUpdate.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.transportModel = JsonSerializer.Deserialize<TransportModel>(payload);
                    break;
                // plugin routines 
                case var _ when command.Equals(MidiCommand.GetPluginSlots.ToString(), StringComparison.OrdinalIgnoreCase):
                    var pluginSlots = JsonSerializer.Deserialize<CubasePluginSlotCollection>(payload);
                    this.HandlePluginSlots(pluginSlots);
                    break;
                case var _ when command.Equals(MidiCommand.GetPluginSlotsComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.HandlePluginSlotsComplete();
                    break;
                case var _ when command.Equals(MidiCommand.GetPluginParameters.ToString(), StringComparison.OrdinalIgnoreCase):
                    var pluginParameters = JsonSerializer.Deserialize<CubasePluginParameterCollection>(payload);
                    this.HandlePluginParameters(pluginParameters);
                    break;
                case var _ when command.Equals(MidiCommand.GetPluginParametersComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.HandlePluginParametersComplete();
                    break;
                case var _ when command.Equals(MidiCommand.GetAvailablePlugins.ToString(), StringComparison.OrdinalIgnoreCase):
                    var pluginDetails = JsonSerializer.Deserialize<CubasePluginDetailCollection>(payload);
                    this.HandlePluginDetails(pluginDetails);
                    break;
                case var _ when command.Equals(MidiCommand.GetAvailablePluginsComplete.ToString(), StringComparison.OrdinalIgnoreCase):
                    this.HandlePluginDetailsComplete();
                    break;
                default:
                    logger.LogInformation(
                        "Unhandled MIDI command: {Command} Payload: {Payload}",
                        command,
                        payload);
                    break;
            }
        }

        private void HandleCueLevelsUpdated()
        {
            this.inGettingCueLevels = false;
            this.cueLevels.HaveAtLeastOneChange = false;
            foreach (var callback in GetCueLevelsEndCallbacks)
            {
                try
                {
                    callback.Invoke();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error invoking GetCueLevelsEnd callback.");
                }
            }

        }

        private void HandlePluginSlots(CubasePluginSlotCollection cubasePluginSlots)
        {
            foreach (var handler in this.registeredPluginSlotCallBacks)
            {
                handler.Invoke(cubasePluginSlots);
            }
        }

        private void HandlePluginParameters(CubasePluginParameterCollection cubasePluginParameters)
        {
            foreach (var handler in this.registeredPluginParameterCallBacks)
            {
                handler.Invoke(cubasePluginParameters);
            }
        }

        private void HandlePluginDetails(CubasePluginDetailCollection cubasePluginDetails)
        {
            foreach (var handler in this.registeredPluginDetailCallBacks)
            {
                handler.Invoke(cubasePluginDetails);
            }
        }

        private void HandlePluginParametersComplete()
        {
            foreach (var handler in this.registeredPluginParameterCompleteCallBacks)
            {
                handler.Invoke();
            }
        }

        private void HandlePluginSlotsComplete()
        {
            foreach (var handler in this.registeredSlotsCompleteCallBack)
            {
                handler.Invoke();
            }
        }

        private void HandlePluginDetailsComplete()
        {
            foreach (var handler in this.registeredPluginDetailsCompleteCallBack)
            {
                handler.Invoke();
            }
        }

        private void HandleLocationChange(TransportLocaton transportLocaton)
        {
            this.transportLocation = new TransportLocationCollection(transportLocaton);
        }

        private void HandleChannelChange(Track track)
        {
            if (track == null) return;
            this.tracks.UpdateTrack(track);
        }

        private void HandleCueLevelChange(CueLevelChange cueLevelChange)
        {
            if (cueLevelChange == null)
                return;

            this.cueLevels.UpdateCueLevel(cueLevelChange);
        }

        private void HandleShutDown()
        {
            this.tracks = new TrackCollection();
            this.cueLevels = new CueLevelCollection();
            this.transportLocation = new TransportLocationCollection();
            this.transportModel = new TransportModel();
            this.OnShutDown?.Invoke();
        }

        public void ShutDown()
        {
            this.HandleShutDown();
        }

        private void HandleTracksComplete()
        {
            foreach (var handler in this.registeredTracksCompleteCallBacks)
            {
                handler.Invoke(this.tracks);
            }
        }

        private void HandleReady()
        {
            ReadyReceived = true;

            logger.LogInformation("Cubase MIDI Sync is ready.");

            OnReadyReceived?.Invoke();
        }

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;

            try
            {
                cancellationTokenSource?.Cancel();

                messageQueue.CompleteAdding();

                workerTask?.Wait(TimeSpan.FromSeconds(2));
            }
            catch
            {
                // ignore shutdown exceptions
            }

            if (midiDriver != null)
            {
                midiDriver.MidiMessageReceived -= MidiDriver_MidiMessageReceived;
                midiDriver.Dispose();
            }

            cancellationTokenSource?.Dispose();
            messageQueue.Dispose();
        }

        public void RegisterForGetCueLevelsEndCallbacks(Action onGetCueLevelsEnd)
        {
            this.GetCueLevelsEndCallbacks.Add(onGetCueLevelsEnd);
        }

        public void DeRegisterForGetCueLevelsEndCallbacks(Action onGetCueLevelsEnd)
        {
            this.GetCueLevelsEndCallbacks.Remove(onGetCueLevelsEnd);
        }

        public void RegisterForTransportMonitoring(Action<bool> onTransportMonitorChanged)
        {
            this.registeredTransportCallbacks.Add(onTransportMonitorChanged);
        }

        public void DeRegisterForTransportMonitoring(Action<bool> onTransportMonitorChanged)
        {
            this.registeredTransportCallbacks.Remove(onTransportMonitorChanged);
        }

        public void GetCueCollection()
        {
            this.inGettingCueLevels = true;
            this.SendSysExMessage(MidiCommand.GetCueLevels, "{}");
        }

        public void GetTracks()
        {
            this.tracks = new TrackCollection();
            this.SendSysExMessage(MidiCommand.Tracks, "{}");
        }

        public void StartTransportMonitoring()
        {
            if (this.Initialised)
            {
                this.SendSysExMessage(MidiCommand.StartTransportEventMonitoring, "{}");
                this.monitoringTransport = true;
                foreach (var transportMonitor in this.registeredTransportCallbacks)
                {
                    transportMonitor.Invoke(true);
                }
            }
        }

        public void StopTransportMonitoring()
        {
            this.SendSysExMessage(MidiCommand.StopTransportEventMonitoring, "{}");
            this.monitoringTransport = false;
            foreach (var transportMonitor in this.registeredTransportCallbacks)
            {
                transportMonitor.Invoke(false);
            }
        }

        public void RegisterForGetPluginSlots(Action<CubasePluginSlotCollection> onPluginSlot)
        {
            this.registeredPluginSlotCallBacks.Add(onPluginSlot);
        }

        public void DeRegisterForGetPluginSlots(Action<CubasePluginSlotCollection> onPluginSlot)
        {
            this.registeredPluginSlotCallBacks.Remove(onPluginSlot);
        }

        public void RegisterForGetPluginParameters(Action<CubasePluginParameterCollection> onPluginParameter)
        {
            this.registeredPluginParameterCallBacks.Add(onPluginParameter);
        }

        public void DeRegisterForGetPluginParameters(Action<CubasePluginParameterCollection> onPluginParameter)
        {
            this.registeredPluginParameterCallBacks.Remove(onPluginParameter);
        }

        public void RegisterForGetPluginParametersComplete(Action onPluginParameterComplete)
        {
            this.registeredPluginParameterCompleteCallBacks.Add(onPluginParameterComplete);
        }

        public void RegisterForTracksComplete(Action<TrackCollection> onTracksComplete)
        {
            this.registeredTracksCompleteCallBacks.Add(onTracksComplete);
        }

        public void DeRegisterForTracksComplete(Action<TrackCollection> onTracksComplete)
        {
            this.registeredTracksCompleteCallBacks.Add(onTracksComplete);
        }

        public void RegisterForGetPluginDetail(Action<CubasePluginDetailCollection> onPluginDetail)
        {
            this.registeredPluginDetailCallBacks.Add(onPluginDetail);
        }

        public void DeRegisterForGetPluginDetail(Action<CubasePluginDetailCollection> onPluginDetail)
        {
            this.registeredPluginDetailCallBacks.Remove(onPluginDetail);
        }

        public void DeRegisterForGetPluginParametersComplete(Action onPluginParameterComplete)
        {
            this.registeredPluginParameterCompleteCallBacks.Remove(onPluginParameterComplete);
        }

        public void RegisterForGetPluginSlotsComplete(Action onPluginSlotComplete)
        {
            this.registeredSlotsCompleteCallBack.Add(onPluginSlotComplete);
        }

        public void DeRegisterForGetPluginSlotsComplete(Action onPluginSlotComplete)
        {
            this.registeredSlotsCompleteCallBack.Remove(onPluginSlotComplete);
        }

        public void RegisterForGetPluginDetailsComplete(Action onPluginDetailComplete)
        {
            this.registeredPluginDetailsCompleteCallBack.Add(onPluginDetailComplete);
        }

        public void DeRegisterForGetPluginDetailsComplete(Action onPluginDetailComplete)
        {
            this.registeredPluginDetailsCompleteCallBack.Remove(onPluginDetailComplete);
        }

        public void RegisterForUpdateCueLevelsEndCallbacks(Action onUpdateCueLevelsEnd)
        {
            this.UpdatedCueLevelsEndCallbacks.Add(onUpdateCueLevelsEnd);
        }

        public void DeRegisterForUpdateCueLevelsEndCallbacks(Action onUpdateCueLevelsEnd)
        {
            this.UpdatedCueLevelsEndCallbacks.Remove(onUpdateCueLevelsEnd);
        }

        public void SuspendCueChecking()
        {
            this.cueTimer.Stop();
        }

        public void ResumeCueChecking()
        {
            this.cueTimer.Start();
        }

        public void ReloadScripts()
        {
            this.HandleShutDown();
            this.SendMidiMessage(CubaseKeyCommand.CreateMidi("Reload Scripts", 22, 1), (err) => { });
        }
    }
}