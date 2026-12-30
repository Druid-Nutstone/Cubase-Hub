using Cubase.Macro.Models;

namespace Cubase.Macro.Services.Plugins
{
    public interface ICubasePluginService
    {
        bool SavePluginSet(CubasePluginOptions cubasePluginOptions, Action<string> onError, Action<string> onProgress);

        bool InsertPlugins(CubasePluginOptions cubasePluginOptions, List<CubasePluginEntry> plugins, Action<string> onError, Action<string> onProgress);

        bool IsCubaseActive();

        List<string> GetTrackNames();

        CubasePluginIndexCollection GetPlugins();
    }
}
