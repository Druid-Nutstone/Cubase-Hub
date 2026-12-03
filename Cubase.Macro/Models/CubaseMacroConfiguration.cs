using Cubase.Macro.Common.Models;
using System.IO;
using System.Text.Json;

namespace Cubase.Macro.Models
{
    public class CubaseMacroConfiguration
    {

        public int MacroPanelHeight { get; set; } = -1;

        public string ResetVisibilityKey { get; set; }

        public int MenuHeight { get; set; } = 80;

        public int KeyHeight { get; set; } = 120;

        public string CubaseExecutable { get; set; } = "Cubase16";

        public string CubaseProjectWindowName { get; set; } = "Cubase Pro Project";

        public bool ReloadWindowsMidiService { get; set; } = false;

        public List<string> SourceCubaseFolders { get; set; } = new List<string>();

        public WindowSettings? CueLevelLocation { get; set; } = null;

        public bool StartTransportMonitoring { get; set; } = true;

        public int LyricFontSize { get; set; } = 12;

        public string LyricViewerFilePath { get; set; } = "C:\\Dev\\Cubase-Hub\\Cubase.Macro.Mobile\\bin\\Debug\\net10.0-windows10.0.19041.0\\win-x64\\Cubase.Macro.Mobile.exe";

        public bool Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions() { WriteIndented = true });
                File.WriteAllText(CubaseMacroConstants.ConfigurationFileName, json);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static CubaseMacroConfiguration Load()
        {
            if (File.Exists(CubaseMacroConstants.ConfigurationFileName))
            {
                return JsonSerializer.Deserialize<CubaseMacroConfiguration>(File.ReadAllText(CubaseMacroConstants.ConfigurationFileName));
            }
            else
            {
                return new CubaseMacroConfiguration();
            }
        }
    }

    public class WindowSettings
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public bool isMaximised { get; set; }
    }
}
