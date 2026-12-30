using Cubase.Macro.Registration;
using Cubase.Macro.Services.Config;
using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.Plugins;
using Cubase.Macro.Services.Scripts.MainService;
using Cubase.Macro.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Nutstone.AI.Assistant.Services.Plugins;

namespace Cubase.Macro.Tests
{
    public class BaseMidiTest
    {
        protected ServiceProvider serviceProvider;

        protected IConfigurationService configurationService;

        protected IMidiService midiService;

        protected IScriptService cLService;

        protected IPLuginManagerService pluginManagerService;

        protected IPluginService pluginService;

        protected ICubasePluginService cubasePluginService;

        public BaseMidiTest(bool? fakeit = false)
        {
            var services = new ServiceCollection();
            services.RegisterCubaseMacro()
                    .AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
            if (fakeit.HasValue && fakeit.Value)
            {
                services.AddSingleton<IMidiService, FakeMidiService>();
            }
            this.serviceProvider = services.BuildServiceProvider();
            this.configurationService = serviceProvider.GetService<IConfigurationService>();
            this.midiService = serviceProvider.GetService<IMidiService>();
            this.pluginManagerService = serviceProvider.GetService<IPLuginManagerService>();
            this.pluginService = serviceProvider.GetService<IPluginService>();
            this.cLService = serviceProvider.GetService<IScriptService>();
            this.cubasePluginService = serviceProvider.GetService<ICubasePluginService>();
            // 

        }


    }
}
