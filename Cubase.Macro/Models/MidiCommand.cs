namespace Cubase.Macro.Models
{

    public enum MidiCommand
    {
        Ready,
        CueLevelChange,
        ChannelChange,
        UpdateCueLevel,
        UpdateCueLevelComplete,
        GetCueLevels,
        GetCueLevelsComplete,
        CommandValueChanged,
        CommandComplete,
        AckUpdate,
        TrackDeleted,
        Reload,
        UpdateMute,
        UpdateSolo,
        LocationChanged,
        StartTransportEventMonitoring,
        StopTransportEventMonitoring,
        GetPluginSlots,

        GetPluginSlotsComplete,
        GetPluginParameters,
        GetPluginParametersComplete,
        UpdatePluginParameter,

        GetAvailablePlugins,
        GetAvailablePluginsComplete,

        InsertPlugin,

        RemovePlugin,

        Tracks,

        TrackUpdate,

        TrackComplete,

        TransportUpdate,

        UpdateTrack,

        UpdateTransport,

        SetTransportLocation,

        ShutDown


    }
}
