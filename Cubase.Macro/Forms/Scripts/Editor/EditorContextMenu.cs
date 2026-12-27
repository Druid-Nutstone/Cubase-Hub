namespace Cubase.Macro.Forms.Scripts.Editor
{
    public class EditorContextMenu : ContextMenuStrip
    {
        public EditorContextMenu(ScriptEditor scriptEditor) : base()
        {
            this.Items.Add(new CopyMenu(scriptEditor));
            this.Items.Add(new PasteMenu(scriptEditor));
            this.Items.Add(new CutMenu(scriptEditor));
            this.Items.Add(new FormatMenu(scriptEditor));
            this.Items.Add(new ScriptFunction(scriptEditor));
        }
    }

    public class ScriptFunction : ToolStripMenuItem
    {
        private ScriptEditor scriptEditor;

        public ScriptFunction(ScriptEditor scriptEditor)
        {
            this.scriptEditor = scriptEditor;
            this.Text = "Goto Function";
        }

        protected override void OnClick(EventArgs e)
        {
            this.scriptEditor.GotoFunctionAtCursor();
        }
    }

    public class CopyMenu : ToolStripMenuItem
    {
        private ScriptEditor Editor;

        public CopyMenu(ScriptEditor editor)
        {
            this.Editor = editor;
            this.Text = "Copy";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            this.Editor.Copy();
        }
    }

    public class PasteMenu : ToolStripMenuItem
    {
        private ScriptEditor Editor;

        public PasteMenu(ScriptEditor editor)
        {
            this.Editor = editor;
            this.Text = "Paste";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            this.Editor.Paste();
        }
    }

    public class FormatMenu : ToolStripMenuItem
    {
        private ScriptEditor Editor;

        public FormatMenu(ScriptEditor editor)
        {
            this.Editor = editor;
            this.Text = "Format";

        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            this.Editor.FormatScript();
        }
    }

    public class CutMenu : ToolStripMenuItem
    {
        private ScriptEditor Editor;

        public CutMenu(ScriptEditor editor)
        {
            this.Editor = editor;
            this.Text = "Cut";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            this.Editor.Cut();
        }
    }
}
