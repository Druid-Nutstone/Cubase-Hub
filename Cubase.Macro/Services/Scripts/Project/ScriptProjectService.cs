using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Config;
using Cubase.Macro.Services.Window;
using System.IO;

namespace Cubase.Macro.Services.Scripts.Project
{
    public class ScriptProjectService : IScriptProjectService
    {
        private readonly IConfigurationService configurationService;

        private readonly IWindowService windowService;

        public ScriptProjectService(IConfigurationService configurationService,
                                    IWindowService windowService)
        {
            this.configurationService = configurationService;
            this.windowService = windowService;
        }

        public bool IsCubaseActive()
        {
            return this.windowService.IsCubaseActive(false);
        }

        public string? GetCubaseProjectScriptDataPath()
        {
            var baseScriptPath = this.GetCubaseProjectScriptPath();
            if (!string.IsNullOrEmpty(baseScriptPath))
            {
                var dataPath = Path.Combine(baseScriptPath, CubaseMacroConstants.Data);
                if (!Directory.Exists(dataPath))
                {
                    Directory.CreateDirectory(dataPath);
                }
                return dataPath;
            }
            return null;
        }

        public string? GetScriptDataPath()
        {
            var dataPath = Path.Combine(CubaseMacroConstants.ScriptFolder, CubaseMacroConstants.Data);
            if (!Directory.Exists(dataPath))
            {
                Directory.CreateDirectory(dataPath);
            }
            return dataPath;
        }


        public string? GetCubaseProjectScriptPath()
        {
            if (this.IsCubaseActive())
            {
                var cubaseProjectName = this.windowService.GetCubaseProjectTitle();
                if (!string.IsNullOrEmpty(cubaseProjectName))
                {
                    var sourceDirectory = GetCubaseProjectFullPath(cubaseProjectName);
                    if (!string.IsNullOrEmpty(sourceDirectory))
                    {
                        var scriptPath = Path.Combine(sourceDirectory, CubaseMacroConstants.Script);
                        if (!Directory.Exists(scriptPath))
                        {
                            Directory.CreateDirectory(scriptPath);
                        }
                        return scriptPath;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private string? GetCubaseProjectFullPath(string cubaseProjectName)
        {

            foreach (var folder in this.configurationService.Configuration.SourceCubaseFolders)
            {
                var projectFile = Directory.GetFiles(folder, $"*{cubaseProjectName}*.cpr");
                if (projectFile.Length > 0)
                {
                    // only use first path
                    return Path.GetDirectoryName(projectFile.First());
                }
            }
            return null;
        }
    }
}
