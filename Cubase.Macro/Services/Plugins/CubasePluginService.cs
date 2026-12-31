using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.Tracks;
using Cubase.Macro.Services.Window;
using System.IO;

namespace Cubase.Macro.Services.Plugins
{
    public class CubasePluginService : ICubasePluginService
    {
        private readonly IPLuginManagerService pluginManager;

        private readonly IMidiService midiService;

        private readonly ICubaseTrackService trackService;

        private readonly IWindowService windowService;

        public CubasePluginService(IPLuginManagerService puginManagerService,
                                   IMidiService midiService,
                                   IWindowService windowService,
                                   ICubaseTrackService cubaseTrackService)
        {
            this.pluginManager = puginManagerService;
            this.trackService = cubaseTrackService;
            this.midiService = midiService;
            this.windowService = windowService;
        }

        public CubasePluginIndexCollection GetPlugins()
        {
            return CubasePluginIndexCollection.Load();
        }

        public bool IsCubaseActive()
        {
            return this.midiService.Initialised && this.windowService.IsCubaseMainWindowActive();
        }

        public List<string> GetTrackNames()
        {
            return this.midiService.TrackCollection
                .OrderByDescending(x => x.Selected)
                .ThenBy(x => x.Name)
                .Select(x => x.Name)
                .ToList();
        }

        public bool InsertPlugins(CubasePluginOptions cubasePluginOptions, List<CubasePluginEntry> plugins, Action<string> onError, Action<string> onProgress)
        {
            if (!VerifyRequest(cubasePluginOptions, onError, onProgress))
            {
                return false;
            }
            onProgress("Starting insert/update");
            var slots = this.pluginManager.GetCubasePluginSlots();
            // this gets all available plugins and their plugin id's
            var allPlugins = this.pluginManager.GetAvailablePluginDetail();


            foreach (var pluginEntry in plugins)
            {
                var pluginID = allPlugins.GetPluginByName(pluginEntry.Name).PluginID;


                onProgress($"updating {pluginEntry.Name}");
                var pluginParameterFolderLocation = Path.Combine(CubaseMacroConstants.CubasePluginFolder, pluginEntry.ParentId.ToString());
                var pluginParameterLocation = Path.Combine(pluginParameterFolderLocation, $"{pluginEntry.Id.ToString()}.json");
                var parameters = CubasePluginParameterCollection.LoadFromJson(pluginParameterLocation);
                var pluginExists = slots.GetPluginByName(pluginEntry.Name);

                if (pluginExists == null)
                {
                    onProgress($"plugin {pluginEntry.Name} is NEW");
                    var freeSlot = slots.FirstOrDefault(x => string.IsNullOrEmpty(x.PluginName));
                    this.pluginManager.InsertPluginIntoCurrentTrack(new CubaseInsertPlugin()
                    {
                        PluginID = pluginID,
                        PluginName = pluginEntry.Name,
                        SlotID = freeSlot.SlotID
                    });
                    // refresh available slots - because this one is now taken!
                    slots = this.pluginManager.GetCubasePluginSlots();
                }

                // update parameters 
                onProgress($"updating {parameters.Count} parameters");
                foreach (var parameter in parameters)
                {
                    this.pluginManager.UpdatePluginParameter(new UpdateCubasePluginParameter()
                    {
                        DisplayValue = parameter.DisplayValue,
                        Name = parameter.Name,
                        PluginID = slots.GetPluginByName(pluginEntry.Name).PluginID,
                        ProcessValue = parameter.ProcessValue,
                        Tag = parameter.Tag,
                        Units = parameter.Units,
                        UseValue = parameter.UseValue,
                    });
                }
            }
            return true;
        }

        public bool SavePluginSet(CubasePluginOptions cubasePluginOptions, Action<string> onError, Action<string> onProgress)
        {
            if (!VerifyRequest(cubasePluginOptions, onError, onProgress))
            {
                return false;
            }

            CubasePluginIndexCollection cubasePluginIndex = CubasePluginIndexCollection.Load();

            onProgress($"Createing Plugin set {cubasePluginOptions.PluginSetName}");
            var pluginSet = cubasePluginIndex.CreatePluginSet(cubasePluginOptions.PluginSetName);

            // get a list of plugins 
            var trackPlugins = this.pluginManager.GetCubasePluginSlots()
                                                 .Where(x => !string.IsNullOrEmpty(x.PluginName));
            // and the parameters for the plugin 
            foreach (var pluginSlot in trackPlugins)
            {
                onProgress($"GettIng Plugin details {pluginSlot.PluginName}");
                var pluginCollection = this.pluginManager.GetPluginParameters(pluginSlot);
                pluginSet.AddPlugin(pluginSlot.PluginName, pluginCollection);
            }
            cubasePluginIndex.Save();
            return true;
        }

        private bool VerifyRequest(CubasePluginOptions cubasePluginOptions, Action<string> onError, Action<string> onProgress)
        {
            onProgress("Verifying request");
            if (!this.midiService.Initialised)
            {
                onError("Cubase midi session is not initialised");
                return false;
            }

            if (this.midiService.TrackCollection.Count == 0)
            {
                onError("There are no tracks in the current cubase session");
                return false;
            }

            var selectedTracks = this.midiService.TrackCollection.GetSelectedTracks();

            if (selectedTracks.Count == 0 && string.IsNullOrEmpty(cubasePluginOptions.TrackName))
            {
                onError("There are no tracks selected");
                return false;
            }

            if (selectedTracks.Count == 0 && !string.IsNullOrEmpty(cubasePluginOptions.TrackName))
            {
                onProgress("Deselecting tracks..");
                var tracksToDeselect = selectedTracks.Where(x => x.Name != cubasePluginOptions.TrackName);
                foreach (var deselectTrack in tracksToDeselect)
                {
                    var result = this.trackService.SetTrackValue(TrackUpdateValueType.Selected, deselectTrack.Id, false);
                    if (!result)
                    {
                        onError($"Could not de-select {deselectTrack.Name}");
                        return false;
                    }
                }
            }
            if (!string.IsNullOrEmpty(cubasePluginOptions.TrackName))
            {
                var targetTrack = this.midiService.TrackCollection.FirstOrDefault(x => x.Name == cubasePluginOptions.TrackName);
                if (targetTrack == null)
                {
                    onError($"Target Track {cubasePluginOptions.TrackName} does NOT exist");
                    return false;
                }
                if (!targetTrack.Selected)
                {
                    onProgress($"Selecting {targetTrack.Name}");
                    var result = this.trackService.SetTrackValue(TrackUpdateValueType.Selected, targetTrack.Id, true);
                    if (!result)
                    {
                        onError($"Could not set {targetTrack.Name} to the current track");
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
