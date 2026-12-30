namespace Cubase.Macro.Common.Models
{
    public static class CubaseMacroConstants
    {
        public static string UserAppDataFolderName = "CubaseHub";

        public static string CubaseMacroLog = "CubaseMacroLog-";

        public static string NutstoneLyricNotation = ".nln";

        public static string NutstoneSetListNotation = ".nsn";

        /// <summary>
        /// cls = cubase language script
        /// </summary>
        public static string NutstoneCubaseScript = ".csl";

        public const string Midi = nameof(Midi);

        public const string SysEx = nameof(SysEx);

        public const string Script = nameof(Script);

        public const string Data = nameof(Data);

        public static string UserAppDataFolderPath =
            System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                UserAppDataFolderName);

        public static string LogPath = Path.Combine(UserAppDataFolderPath, "Logs");

        public static string KeyCommandsHtmlLocation { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Steinberg", "Cubase", "MIDI Remote", "Driver Scripts", "README_v1.html");

        public static string KeyCommandsFileLocation { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Steinberg", "Cubase 16_64", "Key Commands.xml");

        public static string MacroConfigurationFileName = Path.Combine(UserAppDataFolderPath, "CubaseMacro.json");

        public static string ConfigurationFileName = Path.Combine(UserAppDataFolderPath, "CubaseMacroConfig.json");

        public static string MidiConfigurationFileName = Path.Combine(UserAppDataFolderPath, "CubaseMidiMacroConfig.json");

        public static string MidiJavascriptFileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Steinberg", "Cubase", "MIDI Remote", "Driver Scripts", "Local", "Nutstone", "VirtualDevice", "Nutstone_VirtualDevice.js");

        public static string ScriptFolder = Path.Combine(UserAppDataFolderPath, "Scripts");

        public static string CubasePluginFolder = Path.Combine(UserAppDataFolderPath, "CubasePlugins");

        public static string NutstoneLyricBaseDirectory = "\\\\192.168.1.100\\Utilities\\Files\\Downloads\\Lyrics";

        public static string NutstoneSetListBaseDirectory = "\\\\192.168.1.100\\Utilities\\Files\\Downloads\\Lyrics\\SetList";

        // C:\Users\david\OneDrive\Documents\Steinberg\Cubase\User Presets\Project Logical Editor

        public static string PleDirectoryMacroLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Steinberg", "Cubase", "User Presets", "Project Logical Editor");


    }
}
