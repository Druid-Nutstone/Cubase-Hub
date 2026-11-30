using System.ComponentModel;
using System.IO;

namespace Cubase.Macro.Forms.Scripts.Editor
{
    public class ScriptContextMenu : ContextMenuStrip
    {
        private ScriptIndexControl scriptIndexControl;

        public ScriptContextMenu(ScriptIndexControl scriptIndexControl)
        {
            this.scriptIndexControl = scriptIndexControl;
            this.Items.Add(new DeleteMenuItem(scriptIndexControl));
        }
    }

    public class BaseMenuItem : ToolStripMenuItem
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ScriptIndexControl ScriptIndex { get; set; }

        public BaseMenuItem(ScriptIndexControl scriptIndexControl)
        {
            this.ScriptIndex = scriptIndexControl;
        }
    }

    public class DeleteMenuItem : BaseMenuItem
    {
        public DeleteMenuItem(ScriptIndexControl scriptIndexControl) : base(scriptIndexControl)
        {
            this.Text = "Delete";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (this.ScriptIndex.SelectedItems.Count > 0)
            {
                var script = this.ScriptIndex.GetSelectedItem();
                if (script != null)
                {
                    File.Delete(script.ScriptPath);
                    this.ScriptIndex.Initialise();
                }
            }
        }
    }
}
