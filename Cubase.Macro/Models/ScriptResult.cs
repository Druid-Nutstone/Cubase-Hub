namespace Cubase.Macro.Models
{
    public class ScriptResult
    {
        public bool Success { get; set; }

        public List<string> DebugLog { get; set; }

        public List<string> ScriptLog { get; set; }

        public static ScriptResult CreateError()
        {
            return new ScriptResult() { Success = false };
        }

        public static ScriptResult CreateError(List<string> debugLog)
        {
            return new ScriptResult() { Success = false, DebugLog = debugLog };
        }

        public static ScriptResult CreateError(List<string> debugLog, List<string> scriptLog)
        {
            return new ScriptResult() { Success = false, DebugLog = debugLog, ScriptLog = scriptLog };
        }

        public static ScriptResult Create(List<string> debugLog, List<string> scriptLog)
        {
            return new ScriptResult() { Success = true, DebugLog = debugLog, ScriptLog = scriptLog };
        }

    }
}
