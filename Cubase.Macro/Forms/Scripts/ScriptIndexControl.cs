using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Scripts.Editor;
using Cubase.Macro.Services.Scripts.Functions;
using Microsoft.Extensions.DependencyInjection;

namespace Cubase.Macro.Forms.Scripts
{
    public class ScriptIndexControl : ListView
    {
        private readonly IServiceProvider serviceProvider;

        private IScriptLoader scriptLoader;

        public ScriptIndexControl(IServiceProvider serviceProvider) : base()
        {
            this.Dock = DockStyle.Fill;
            this.serviceProvider = serviceProvider;
            this.View = View.Details;
            this.MultiSelect = false;
            this.DoubleBuffered = true;
            this.FullRowSelect = true;
            this.ContextMenuStrip = new ScriptContextMenu(this);
            this.AddHeader("Name");
            this.AddHeader("Description");
            this.AddHeader("Date");
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            var script = this.GetSelectedItem();
            if (script != null)
            {
                var editScriptForm = new EditScriptForm(this.serviceProvider)
                {
                    Script = script
                };
                editScriptForm.Show();
            }

        }

        public ScriptInfo? GetSelectedItem()
        {
            if (this.SelectedItems.Count > 0)
            {
                return (this.SelectedItems[0] as ScriptIndexListViewItem).Script;
            }
            return null;
        }

        public void Initialise()
        {
            this.Items.Clear();
            this.scriptLoader = serviceProvider.GetService<IScriptLoader>();
            var scripts = this.scriptLoader.GetScripts((err) =>
            {
                System.Windows.Forms.MessageBox.Show($"Error one or more script. {err}");
            });
            foreach (var script in scripts)
            {
                this.Items.Add(new ScriptIndexListViewItem(script));
            }
            this.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            this.Columns[this.Columns.Count - 1].Width = -2;
        }

        public void AddHeader(string text)
        {
            this.Columns.Add(text);
        }
    }

    public class ScriptIndexListViewItem : ListViewItem
    {
        public ScriptInfo Script { get; set; }

        public ScriptIndexListViewItem(ScriptInfo script)
        {
            this.Script = script;
            this.Text = script.Name;
            this.SubItems.Add(script.Description);
            this.SubItems.Add(script.LastModified.ToShortDateString());
        }
    }
}
