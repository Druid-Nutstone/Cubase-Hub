using Cubase.Macro.Common.Models;
using System.IO;
using System.Text.Json;

namespace Cubase.Macro.Models
{
    /*
         plugincollection
             --> pluginindex 
                      --> pluginslot
                            -->
     
     */
    public class CubasePluginIndexCollection : List<CubasePluginSet>
    {
        private static string IndexFileName = "CubasePluginIndex.json";

        public CubasePluginSet CreatePluginSet(string pluginSetName)
        {

            var pluginSet = new CubasePluginSet()
            {
                Name = pluginSetName,
            };
            this.Add(pluginSet);
            var pluginSetFolder = Path.Combine(CubaseMacroConstants.CubasePluginFolder, pluginSet.Id.ToString());
            if (!Directory.Exists(pluginSetFolder))
            {
                Directory.CreateDirectory(pluginSetFolder);
            }
            return pluginSet;
        }

        public bool Save()
        {
            try
            {
                var indexFileName = GetIndexFileName();
                var asJson = JsonSerializer.Serialize(this, new JsonSerializerOptions() { WriteIndented = true });
                File.WriteAllText(indexFileName, asJson);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static CubasePluginIndexCollection Load()
        {
            var indexFileName = GetIndexFileName();

            if (!System.IO.File.Exists(GetIndexFileName()))
            {
                return new CubasePluginIndexCollection();
            }
            var asJson = System.IO.File.ReadAllText(GetIndexFileName());
            return JsonSerializer.Deserialize<CubasePluginIndexCollection>(asJson);
        }

        static string GetIndexFileName()
        {
            var sourceFolder = CubaseMacroConstants.CubasePluginFolder;
            if (!Directory.Exists(sourceFolder))
            {
                Directory.CreateDirectory(sourceFolder);
            }
            return Path.Combine(sourceFolder, IndexFileName);
        }
    }

    public class CubasePluginSet
    {
        public string Name { get; set; }

        public Guid Id { get; set; } = Guid.NewGuid();

        public void AddPlugin(string pluginName, CubasePluginParameterCollection parameters)
        {
            var pluginEntry = new CubasePluginEntry()
            {
                Name = pluginName,
            };
            this.Plugins.Add(pluginEntry);
            pluginEntry.SaveParameters(parameters, this.Id);

        }

        public List<CubasePluginEntry> Plugins { get; set; } = new();
    }

    public class CubasePluginEntry
    {

        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ParentId { get; set; }

        public string Name { get; set; }

        public void SaveParameters(CubasePluginParameterCollection parameters, Guid parentId)
        {
            this.ParentId = parentId;
            var directoryLocation = Path.Combine(CubaseMacroConstants.CubasePluginFolder, parentId.ToString());
            Directory.CreateDirectory(directoryLocation);
            parameters.SaveToJson(Path.Combine(directoryLocation, $"{this.Id.ToString()}.json"));
        }
    }
}
