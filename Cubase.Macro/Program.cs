using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Configuration;
using Cubase.Macro.Forms.Lyrics;
using Cubase.Macro.Forms.Scripts;
using Cubase.Macro.Registration;
using Cubase.Macro.Services.Config;
using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.WebSockets;
using Cubase.Macro.Services.Window;
using Cubase.Macro.Services.WindowsServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nutstone.AI.Assistant.Forms.Chat;
using Nutstone.AI.Assistant.Registration;
using Serilog;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Shell;

namespace Cubase.Macro
{
    public static class Program
    {
        [DllImport("shell32.dll")]
        private static extern int SetCurrentProcessExplicitAppUserModelID(string AppID);

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.SetCompatibleTextRenderingDefault(false);


            SetCurrentProcessExplicitAppUserModelID("DavidNuttall.CubaseMacro");

            var host = CreateHostApiAndServices();

            // var services = InstallServices();

            SetJumpListItems();

            var logPath = Path.Combine(
                  CubaseMacroConstants.LogPath,
                  $"{CubaseMacroConstants.CubaseMacroLog}.log");

            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                  logPath,
                  rollingInterval: RollingInterval.Day,
                  retainedFileCountLimit: 10)
                .CreateLogger();

            LoadForm(host, args);

        }

        static void LoadForm(IHost host, string[] args)
        {
            if (args.Count() < 1)
            {
                try
                {
                    // get main form 
                    var mainForm = host.Services.GetService<MainForm>();
                    // mainForm.WindowState = FormWindowState.Minimized;
                    StartMidiService(host);
                    // start websocket api 
                    _ = host.RunAsync();
                    Application.Run(host.Services.GetService<MainForm>());
                }
                catch (Exception ex)
                {
                    string exString = ex.Message;
                    while (ex.InnerException != null)
                    {
                        ex = ex.InnerException;
                        exString += $"{Environment.NewLine}{ex.Message}";
                    }
                    MessageBox.Show($"Exception occured in Cubase Macro {Environment.NewLine}{exString}");
                }
            }
            else
            {
                var options = args[0];
                if (options == "ai")
                {
                    var chatForm = host.Services.GetService<ChatForm>();
                    chatForm.Initialise();
                    Application.Run(chatForm);
                }

                if (options == "settings")
                {
                    var configForm = host.Services.GetService<SettingsForm>();
                    Application.Run(configForm);
                }
                if (options == "lyrics")
                {
                    var lyricForm = host.Services.GetService<LyricViewerForm>();
                    Application.Run(lyricForm);
                }
                if (options == "midicontrol")
                {
                    var config = host.Services.GetService<IConfigurationService>();
                    config?.ReloadConfiguration();
                    var externalMidiControl = config.Configuration.LyricViewerFilePath;
                    if (!string.IsNullOrEmpty(externalMidiControl))
                    {
                        Process openMidiControl = new Process();
                        openMidiControl.StartInfo.FileName = externalMidiControl;
                        openMidiControl.Start();
                        return;
                    }
                }
                if (options == "scripts")
                {
                    var config = host.Services.GetService<IConfigurationService>();
                    config?.ReloadConfiguration();
                    var scriptsForm = host.Services.GetService<ScriptMainForm>();
                    Application.Run(scriptsForm);
                }
            }
        }

        static void StartMidiService(IHost host)
        {
            Log.Logger.Information($"Loading Config from {CubaseMacroConstants.ConfigurationFileName}");
            var configurationService = host.Services.GetService<IConfigurationService>();
            configurationService?.ReloadConfiguration();

            var windowsService = host.Services.GetService<IWindowsControllerService>();

            var shouldReloadWindowsMidiService = false;

            if (configurationService?.Configuration != null)
            {
                shouldReloadWindowsMidiService = configurationService.Configuration.ReloadWindowsMidiService;

                if (shouldReloadWindowsMidiService)
                {
                    windowsService.StopMidiWindowsService();
                }
            }

            var midiService = host.Services.GetService<IMidiService>();
            midiService.Initialise();

            if (shouldReloadWindowsMidiService)
            {
                windowsService.StartMidiWindowsService();
            }

            while (!midiService.Initialised)
            {
                Thread.Sleep(100);
            }

            //var conditionalServices = host.Services.GetService<IConditionalMacroService>();
            //conditionalServices.Initialise();
        }


        static void SetJumpListItems()
        {
            var jumpList = new JumpList();
            jumpList.JumpItems.Add(new JumpTask
            {
                Title = "Open Settings",
                Arguments = "settings",
                ApplicationPath = Application.ExecutablePath,
                IconResourcePath = Application.ExecutablePath,
                IconResourceIndex = 0
            });
            jumpList.JumpItems.Add(new JumpTask
            {
                Title = "Open Lyrics",
                Arguments = "lyrics",
                ApplicationPath = Application.ExecutablePath,
                IconResourcePath = Application.ExecutablePath,
                IconResourceIndex = 0
            });
            jumpList.JumpItems.Add(new JumpTask
            {
                Title = "Open AI",
                Arguments = "ai",
                ApplicationPath = Application.ExecutablePath,
                IconResourcePath = Application.ExecutablePath,
                IconResourceIndex = 0
            });
            jumpList.JumpItems.Add(new JumpTask
            {
                Title = "Open Midi Control",
                Arguments = "midicontrol",
                ApplicationPath = Application.ExecutablePath,
                IconResourcePath = Application.ExecutablePath,
                IconResourceIndex = 0
            });
            jumpList.JumpItems.Add(new JumpTask
            {
                Title = "Open Scripts",
                Arguments = "scripts",
                ApplicationPath = Application.ExecutablePath,
                IconResourcePath = Application.ExecutablePath,
                IconResourceIndex = 0
            });
            jumpList.Apply();
        }


        public static IHost CreateHostApiAndServices()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddLogging(builder =>
                    {
                        builder.ClearProviders();
                        builder.AddSerilog();
                        builder.AddFilter(
                            "Microsoft.AspNetCore.WebSockets",
                            LogLevel.Trace);

                        builder.AddFilter(
                            "Microsoft.AspNetCore.Server.Kestrel",
                            LogLevel.Debug);
                    });

                    services
                        .RegisterCubaseMacro()
                        .RegisterAiAssistance() // register nutstone ai services and forms
                        .RegisterCubaseHubServices()
                        .AddScoped<MainForm>();
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.ConfigureKestrel(options =>
                    {
                        options.ListenAnyIP(8014);
                        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
                    });
                    webBuilder.UseKestrel()
                        .Configure(app =>
                        {
                            app.UseWebSockets();
                            app.Use(async (context, next) =>
                            {
                                if (context.WebSockets.IsWebSocketRequest)
                                {
                                    var midi = context.RequestServices.GetRequiredService<IMidiService>();
                                    var config = context.RequestServices.GetRequiredService<IConfigurationService>();
                                    var windowService = context.RequestServices.GetRequiredService<IWindowService>();
                                    var ip = context.Connection.RemoteIpAddress?.ToString();
                                    var remoteMidiService = context.RequestServices.GetRequiredService<IRemoteMidiService>();
                                    var port = context.Connection.RemotePort;

                                    Log.Information($"WebSocket connection from {ip}:{port}");
                                    using var ws = await context.WebSockets.AcceptWebSocketAsync();
                                    await CubaseSockets.HandleWebSocket(ws, midi, Log.Logger, windowService, config, remoteMidiService);
                                }
                                else
                                {
                                    await next();
                                }
                            });
                        });
                })
                .Build();
        }
    }


}