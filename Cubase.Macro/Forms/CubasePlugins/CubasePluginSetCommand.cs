using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.CubasePlugins
{
    public class CubasePluginSetCommand
    {
        public CubasePluginSetAction Command { get; set; }

        public CubasePluginSet PluginSet { get; set; }

        public static CubasePluginSetCommand Create(CubasePluginSet pluginSet, CubasePluginSetAction command)
        {
            return new CubasePluginSetCommand()
            {
                Command = command,
                PluginSet = pluginSet
            };
        }

    }

    public enum CubasePluginSetAction
    {
        InsertToTrack = 0,

    }
}
