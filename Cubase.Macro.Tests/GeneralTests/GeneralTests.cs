using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
using System.Diagnostics;

namespace Cubase.Macro.Tests.GeneralTests
{
    [TestClass]
    public class GeneralTests
    {
        [TestMethod]
        public void Test_Processes()
        {
            var windows = Process.GetProcesses().Select(x => x.MainWindowTitle);
        }

        [TestMethod]
        public void Can_Create_A_Cubase_Plugin_Collection()
        {
            var cubasePluginOptions = new CubasePluginOptions()
            {
                PluginSetName = "The second Plugin Set",
                TrackName = "TestCubasePlugins"
            };

            var pluginSlots = new CubasePluginSlotCollection
            {
                new CubasePluginSlot() { PluginName = "compressor" },
                new CubasePluginSlot() { PluginName = "frequency" }
            };

            var index = CubasePluginIndexCollection.Load();

            var pluginSet = index.CreatePluginSet(cubasePluginOptions.PluginSetName);

            foreach (var pluginSlot in pluginSlots)
            {
                var pluginCollection = new CubasePluginParameterCollection()
                {
                    new CubasePluginParameter() { Name = "Param1", DisplayValue = "Knob"},
                    new CubasePluginParameter() { Name = "Param2", DisplayValue = "Knob2"}
                };
                pluginSet.AddPlugin(pluginSlot.PluginName, pluginCollection);
            }
            index.Save();
        }

    }
}
