using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.Scripts.Editor
{
    public partial class ScriptResultControl : UserControl
    {
        private ScriptResultViewer logViewer;

        private ScriptResult scriptResult;

        public ScriptResultControl()
        {
            InitializeComponent();
            this.logViewer = new ScriptResultViewer();
            this.LogPanel.Controls.Add(this.logViewer);
            this.SelectedLogType.Items.AddRange(Enum.GetNames<LogType>().ToArray());
            this.SelectedLogType.SelectedIndex = 0;
            this.SelectedLogType.SelectedIndexChanged += SelectedLogType_SelectedIndexChanged;
        }

        private void SelectedLogType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var scriptType = Enum.Parse<LogType>(this.SelectedLogType.SelectedItem.ToString(), true);
            switch (scriptType)
            {
                case LogType.Debug:
                    this.logViewer.ShowLog(this.scriptResult.DebugLog);
                    break;
                case LogType.Script:
                    this.logViewer.ShowLog(this.scriptResult.ScriptLog);
                    break;
                case LogType.All:
                    var allLogs = new List<string>();
                    allLogs.AddRange(this.scriptResult.ScriptLog);
                    allLogs.AddRange(this.scriptResult.DebugLog);
                    this.logViewer.ShowLog(allLogs);
                    break;
            }
        }

        public void InitialiseScriptResult(ScriptResult scriptResult)
        {
            this.scriptResult = scriptResult;
            this.logViewer.ShowLog(scriptResult.ScriptLog);
        }

        public void UpdateMessage(string msg, bool isError)
        {
            this.MessageLabel.ForeColor = isError ? Color.IndianRed : Color.Green;
            this.MessageLabel.Text = msg;
            this.MessageLabel.Refresh();
        }

    }

    public enum LogType
    {
        Script,
        Debug,
        All
    }
}
