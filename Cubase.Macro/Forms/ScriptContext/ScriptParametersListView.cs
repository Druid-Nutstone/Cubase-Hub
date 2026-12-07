using Cubase.Macro.Common.Models;
using Cubase.Macro.Extensions;

namespace Cubase.Macro.Forms.ScriptContext
{
    public class ScriptParametersListView : ListView
    {
        private Action<ScriptInfo> scriptAction;

        private ScriptInfo script;

        public ScriptParametersListView(Action<ScriptInfo> scriptInfoAction) : base()
        {
            this.scriptAction = scriptInfoAction;
            this.View = View.Details;
            this.DoubleBuffered = true;
            this.MultiSelect = false;
            this.FullRowSelect = true;
            this.Dock = DockStyle.Fill;
            this.AddHeader("Name");
            this.AddHeader("Value");
            this.AddHeader("Script");
            this.ContextMenuStrip = new ScriptListViewContextMenu(this);
            var rowSpacer = new ImageList
            {
                ImageSize = new Size(1, 32) // Width = 1, Height = desired row height in pixels
            };
            this.SmallImageList = rowSpacer;
        }

        public void AddHeader(string text)
        {
            this.Columns.Add(text);
        }

        public void Clear()
        {
            this.Items.Clear();
        }

        public void UpdateScript(ScriptInfo scriptInfo)
        {
            this.scriptAction.Invoke(scriptInfo);
        }

        public void AddScript(ScriptInfo scriptInfo)
        {
            foreach (var parameter in scriptInfo.Parameters)
            {
                this.Items.Add(new ScriptParametersListViewItem(parameter, scriptInfo));
            }
            this.ResizeLastColumnToFill();
        }

        private void ResizeLastColumnToFill()
        {
            if (this.Columns.Count == 0 || this.View != View.Details)
                return;

            this.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);

            int usedWidth = 0;
            for (int i = 0; i < this.Columns.Count - 1; i++)
            {
                if (i == 1)
                {
                    this.Columns[i].Width = 60;
                }
                usedWidth += this.Columns[i].Width;
            }

            int remaining = this.ClientSize.Width - usedWidth;
            this.Columns[this.Columns.Count - 1].Width = Math.Max(remaining, 40);
        }
    }

    public class ScriptParametersListViewItem : ListViewItem
    {
        public ScriptMetaDataParameter ScriptParameter { get; set; }

        public ScriptInfo ScriptInfo { get; set; }

        public ScriptParametersListViewItem(ScriptMetaDataParameter scriptParameter, ScriptInfo script)
        {
            this.Font = new Font(this.Font, FontStyle.Bold);
            this.ScriptInfo = script;
            this.ScriptParameter = scriptParameter;
            this.Text = scriptParameter.Name;
            if (scriptParameter.Value is bool boolVal)
            {
                this.SubItems.Add(boolVal.BoolToYesNo());
            }
            else
            {
                this.SubItems.Add(scriptParameter.Value.ToString());
            }

            this.SubItems.Add(script.Name);
        }
    }

    public class ScriptListViewContextMenu : ContextMenuStrip
    {
        private ScriptParametersListView listView;

        public ScriptListViewContextMenu(ScriptParametersListView listView)
        {
            this.listView = listView;
            listView.SelectedIndexChanged += ListView_SelectedIndexChanged;
        }

        private void ListView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (this.listView.SelectedItems.Count > 0)
            {
                this.Items.Clear();
                var selectedParameter = ((ScriptParametersListViewItem)this.listView.SelectedItems[0]).ScriptParameter;
                var scriptInfo = ((ScriptParametersListViewItem)this.listView.SelectedItems[0]).ScriptInfo;
                if (selectedParameter?.Value is bool boolVal)
                {
                    var newItem = new ToolStripMenuItem()
                    {
                        Text = boolVal.BoolToYesNoFlip()
                    };
                    newItem.Click += (s, e) =>
                    {
                        scriptInfo.Parameters.First(x => x.Name == selectedParameter.Name).Value = newItem.Text.StringToBoolYesyNo();
                        this.listView.UpdateScript(scriptInfo);
                    };
                    this.Items.Add(newItem);
                }
                else
                {
                    var nonBoolItem = new ToolStripMenuItem()
                    {
                        Text = "Edit .."
                    };
                    nonBoolItem.Click += (s, e) =>
                    {
                        var editParameterForm = new EditScriptParameterForm(selectedParameter);
                        if (editParameterForm.ShowDialog() == DialogResult.OK)
                        {
                            this.listView.UpdateScript(scriptInfo);
                        }
                    };
                    this.Items.Add(nonBoolItem);
                }
            }
        }
    }
}
