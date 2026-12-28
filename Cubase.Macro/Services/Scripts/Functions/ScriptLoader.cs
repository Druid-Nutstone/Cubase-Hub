using Cubase.Macro.Common.Models;
using Cubase.Macro.Models;
using System.IO;

namespace Cubase.Macro.Services.Scripts.Functions
{
    public class ScriptLoader : IScriptLoader
    {
        private sealed record ScriptFileInfo(string FullPath, DateTime LastModified);


        public string? GetFullyQualifiedScriptName(string scriptName, Action<string> onError)
        {
            if (!Directory.Exists(CubaseMacroConstants.ScriptFolder))
            {
                onError($"Cubase script directory {CubaseMacroConstants.ScriptFolder} does not exist");
                return null;
            }
            scriptName = !Path.HasExtension(scriptName) ? Path.Combine(CubaseMacroConstants.ScriptFolder, scriptName) : scriptName;
            if (!File.Exists(scriptName))
            {
                onError($"{scriptName} does not exist");
                return null;
            }
            return scriptName;
        }


        public ScriptCollection GetScripts(Action<string> onError)
        {
            // get scripts

            if (!Directory.Exists(CubaseMacroConstants.ScriptFolder))
            {
                onError($"Cubase script directory {CubaseMacroConstants.ScriptFolder} does not exist");
                return null;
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
                        Parameters = scriptInfo.Parameters,
                        Imports = scriptInfo.Imports
                    });
                }
            }
            return scriptCollection;
        }

        public List<Statement>? LoadScriptFromFile(string fileName, Action<string> onError, Action<string> onProgress, out ScriptInfo? scriptInformation)
        {
            scriptInformation = null;
            if (!File.Exists(fileName))
            {
                scriptInformation = null;
                onError($"Script file {fileName} does not exist");
                return null;
            }
            var scriptText = this.GetExpandedScript(fileName, onError);
            if (scriptText != null)
            {
                return this.LoadScriptFromText(scriptText, onError, onProgress, out scriptInformation);
            }
            return null;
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
                        Parameters = metaAndStatements.Parameters,
                        Imports = metaAndStatements.Imports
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
                    Parameters = scriptInfo.Parameters,
                    Imports = scriptInfo.Imports
                };
            }
            return null;
        }

        public string? GetImportScript(string importScriptName)
        {
            if (!Directory.Exists(CubaseMacroConstants.ScriptFolder))
            {
                return null;
            }
            var scriptFile = Path.Combine(CubaseMacroConstants.ScriptFolder, $"{importScriptName.Trim()}{CubaseMacroConstants.NutstoneCubaseScript}");
            if (File.Exists(scriptFile))
            {
                return File.ReadAllText(scriptFile);
            }
            return null;
        }

        public string GetExpandedScript(string scriptName, Action<string> onError)
        {
            var knownScripts = this.GetScripts(onError);
            if (knownScripts == null)
            {
                return null;
            }

            ScriptMetdataAndText fullScript = null;

            var rootScriptMetaData = GetMetaData(scriptName, out var scriptText);

            if (rootScriptMetaData == null)
            {
                return null;
            }

            var metaData = EnumerateScriptImportParameters(fullScript, rootScriptMetaData, string.Empty, onError);

            // add parameters 
            var allParameters = new List<string>();
            var quote = '"';
            foreach (var param in metaData.MetaData.Parameters)
            {
                allParameters.Add($"[Parameter({quote.ToString() + param.Name + quote.ToString()},{param.Value},{param.isPersisted})]");
            }
            metaData.ScriptText = string.Join(Environment.NewLine, allParameters)
                                + Environment.NewLine
                                + metaData.ScriptText
                                + Environment.NewLine
                                + GetScriptText(scriptText);

            return metaData.ScriptText;


            MacroScriptMetaData? GetMetaData(string scriptName, out string scriptText)
            {
                scriptText = string.Empty;
                if (!Path.IsPathRooted(scriptName))
                {
                    var scriptExists = knownScripts?.FirstOrDefault(x => x.Name == scriptName);
                    if (scriptExists == null)
                    {
                        onError($"Could not find {scriptName}");
                        return null;
                    }
                    scriptName = scriptExists.ScriptPath;
                }
                if (File.Exists(scriptName))
                {
                    scriptText = File.ReadAllText(scriptName);
                    var lexParser = new LexParser();
                    var tokens = lexParser.Parse(scriptText);
                    var macroParser = new MacroParser(tokens);
                    return macroParser.ParseScriptMetaData(onError, false);
                }
                else
                {
                    onError($"script {scriptName} does not exist");
                    return null;
                }
            }

            ScriptMetdataAndText EnumerateScriptImportParameters(ScriptMetdataAndText? source, MacroScriptMetaData metaData, string scriptText, Action<string> onError)
            {
                if (source == null)
                {
                    source = new ScriptMetdataAndText
                    {
                        MetaData = metaData
                    };
                }

                // stripout any imports and parameters

                source.ScriptText += $"{Environment.NewLine}{GetScriptText(scriptText)}";

                if (metaData.Imports.Count > 0)
                {
                    foreach (var import in metaData.Imports)
                    {
                        var importMetaData = GetMetaData(import, out var scriptTextChild);
                        if (importMetaData != null)
                        {
                            source.MetaData.Parameters.AddRange(importMetaData.Parameters);
                            source = EnumerateScriptImportParameters(source, importMetaData, scriptTextChild, onError);
                        }

                    }
                }

                return source;
            }

            string GetScriptText(string scriptText)
            {
                var asLines = scriptText.Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var newLines = asLines.Where(x => !x.StartsWith('['));
                return string.Join(Environment.NewLine, newLines);
            }
        }
    }
}
