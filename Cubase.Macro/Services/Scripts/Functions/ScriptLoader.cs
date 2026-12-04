using Cubase.Macro.Common.Models;
using System.IO;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class ScriptLoader : IScriptLoader
    {
        private sealed record ScriptFileInfo(string FullPath, DateTime LastModified);

        public ScriptCollection GetScripts(Action<string> onError)
        {
            // get scripts
            if (!Directory.Exists(CubaseMacroConstants.ScriptFolder))
            {
                return new ScriptCollection();
            }

            var scriptFiles = new DirectoryInfo(CubaseMacroConstants.ScriptFolder)
                  .EnumerateFiles($"*{CubaseMacroConstants.NutstoneCubaseScript}")
                  .OrderByDescending(file => file.LastWriteTime) // or LastWriteTimeUtc
                  .Select(file => new ScriptFileInfo(file.FullName, file.LastWriteTime))
                  .ToList();

            var scriptCollection = new ScriptCollection();
            foreach (var scriptFile in scriptFiles)
            {
                var content = File.ReadAllText(scriptFile.FullPath);
                var scriptParser = new MacroParser(new LexParser().Parse(content));
                var scriptInfo = scriptParser.ParseScriptMetaData((err) =>
                {
                    var newErr = $"Error loading script {scriptFile}{Environment.NewLine}{err}";
                    onError.Invoke(newErr);
                });
                if (scriptInfo != null)
                {
                    scriptCollection.Add(new ScriptInfo()
                    {
                        Name = scriptInfo.Name,
                        Description = scriptInfo.Description,
                        ScriptPath = scriptFile.FullPath,
                        LastModified = scriptFile.LastModified,
                        Parameters = scriptInfo.Parameters
                    });
                }
            }
            return scriptCollection;
        }

        public List<Statement>? LoadScriptFromFile(string fileName, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation)
        {
            if (!File.Exists(fileName))
            {
                scriptInformation = null;
                onError($"Script file {fileName} does not exist");
                return null;
            }
            var scriptText = File.ReadAllText(fileName);
            return this.LoadScriptFromText(scriptText, onError, onProgress, out scriptInformation);
        }

        public List<Statement>? LoadScriptFromScriptName(string scriptName, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation)
        {
            var knownScripts = this.GetScripts(onError);
            var script = knownScripts.FirstOrDefault(x => x.Name.Equals(scriptName, StringComparison.OrdinalIgnoreCase));
            if (script != null)
            {
                return this.LoadScriptFromFile(script.ScriptPath, onError, onProgress, out scriptInformation);
            }
            scriptInformation = null;
            return null;
        }

        public List<Statement> LoadScriptFromText(string scriptText, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation)
        {
            var lexParser = new LexParser();
            onProgress("Converting Script text to tokens");
            var tokens = lexParser.Parse(scriptText);
            var macroParser = new MacroParser(tokens);
            try
            {
                onProgress("Parsing Text and Running Script");
                var metaAndStatements = macroParser.ParseScriptMetaData(onError);
                if (metaAndStatements != null)
                {
                    scriptInformation = new ScriptInfo()
                    {
                        Name = metaAndStatements.Name,
                        Description = metaAndStatements.Description,
                        Parameters = metaAndStatements.Parameters
                    };

                    return metaAndStatements.Statements;
                }
                scriptInformation = null;
                return null;
            }
            catch (Exception ex)
            {
                onError(ex.Message);
                scriptInformation = null;
                return null;
            }
        }

        public ScriptInfo? GetScriptFromFile(string fileName, Action<string> onError)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }
            var content = File.ReadAllText(fileName);
            var scriptParser = new MacroParser(new LexParser().Parse(content));
            var scriptInfo = scriptParser.ParseScriptMetaData(onError);
            var lastModified = File.GetLastWriteTime(fileName);
            if (scriptInfo != null)
            {
                return new ScriptInfo()
                {
                    Name = scriptInfo.Name,
                    Description = scriptInfo.Description,
                    ScriptPath = fileName,
                    LastModified = lastModified,
                    Parameters = scriptInfo.Parameters
                };
            }
            return null;
        }
    }
}
