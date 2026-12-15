namespace Cubase.Macro.Forms.Scripts.Editor
{
    public class ScriptResultViewer : TextBox
    {
        public ScriptResultViewer() : base()
        {
            this.Dock = DockStyle.Fill;
            this.Multiline = true;
            this.BorderStyle = BorderStyle.None;
            this.ReadOnly = true;
            this.ScrollBars = ScrollBars.Both;
        }

        public void ShowLog(List<string>? log)
        {
            if (log != null)
            {
                this.Lines = log.ToArray();
            }
        }
    }
}
