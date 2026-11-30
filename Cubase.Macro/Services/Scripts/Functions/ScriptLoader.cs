using Cubase.Macro.Common.Models;
using System.IO;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class ScriptLoader : IScriptLoader
    {
        private sealed record ScriptFileInfo(string FullPath, DateTime LastModified);

        public ScriptCollection GetScripts()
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
                var scriptInfo = scriptParser.ParseScriptMetaData();
                scriptCollection.Add(new ScriptInfo()
                {
                    Name = scriptInfo.Name,
                    Description = scriptInfo.Description,
                    ScriptPath = scriptFile.FullPath,
                    LastModified = scriptFile.LastModified
                });
            }
            return scriptCollection;
        }

        public List<Statement>? LoadScriptFromFile(string fileName, Action<string> onError, Action<string> onProgress)
        {
            if (!File.Exists(fileName))
            {
                onError($"Script file {fileName} does not exist");
                return null;
            }
            var scriptText = File.ReadAllText(fileName);
            return this.LoadScriptFromText(scriptText, onError, onProgress);
        }

        public List<Statement>? LoadScriptFromScriptName(string scriptName, Action<string> onError, Action<string> onProgress)
        {
            var knownScripts = this.GetScripts();
            var script = knownScripts.FirstOrDefault(x => x.Name.Equals(scriptName, StringComparison.OrdinalIgnoreCase));
            if (script != null)
            {
                return this.LoadScriptFromFile(script.ScriptPath, onError, onProgress);
            }
            return null;
        }

        public List<Statement> LoadScriptFromText(string scriptText, Action<string> onError, Action<string> onProgress)
        {
            var lexParser = new LexParser();
            onProgress("Converting Script text to tokens");
            var tokens = lexParser.Parse(scriptText);
            var macroParser = new MacroParser(tokens);
            try
            {
                onProgress("Parsing Text and Running Script");
                var statements = macroParser.Parse();
                return statements;
            }
            catch (Exception ex)
            {
                onError(ex.Message);
                return null;
            }
        }

        public ScriptInfo? GetScriptFromFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }
            var content = File.ReadAllText(fileName);
            var scriptParser = new MacroParser(new LexParser().Parse(content));
            var scriptInfo = scriptParser.ParseScriptMetaData();
            var lastModified = File.GetLastWriteTime(fileName);
            return new ScriptInfo()
            {
                Name = scriptInfo.Name,
                Description = scriptInfo.Description,
                ScriptPath = fileName,
                LastModified = lastModified
            };
        }
    }
}
