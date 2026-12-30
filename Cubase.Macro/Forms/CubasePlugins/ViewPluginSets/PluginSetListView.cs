using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.CubasePlugins.ViewPluginSets
{
    public class PluginSetListView : ListView
    {
        public PluginSetListView(Action<CubasePluginSetCommand> actionEvent)
        {
            this.View = View.Details;
            this.Columns.Clear();
            this.Dock = DockStyle.Fill;
            this.MultiSelect = false;
            this.FullRowSelect = true;
            this.DoubleBuffered = true;
            this.AddHeader("Plugin Set");
            this.AddHeader("Plugins");
            this.ContextMenuStrip = new PluginListViewContextMenu(this, actionEvent);
        }

        private void ResizeColumnsToFill()
        {
            if (!this.IsHandleCreated || this.Columns.Count < 2) return;

            this.Columns[0].Width = -1; // fit widest item in column 0

            int remaining = this.ClientSize.Width - this.Columns[0].Width;
            // Small buffer helps avoid horizontal scrollbar flicker on DPI/borders
            this.Columns[1].Width = Math.Max(remaining - 2, 100);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.BeginInvoke(ResizeColumnsToFill);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ResizeColumnsToFill();
        }


        private void AddHeader(string header)
        {
            this.Columns.Add(header);
        }

        public void ShowPlugins(List<CubasePluginSet> pluginSet)
        {
            this.BeginUpdate();
            try
            {
                this.Items.Clear();

                foreach (var pluginSetItem in pluginSet)
                {
                    this.Items.Add(new PluginSetListViewItem(pluginSetItem));
                }

                ResizeColumnsToFill();
            }
            finally
            {
                this.EndUpdate();
            }
        }


    }



    public class PluginSetListViewItem : ListViewItem
    {
        public CubasePluginSet PluginSet { get; set; }

        public PluginSetListViewItem(CubasePluginSet cubasePluginSet) : base()
        {
            this.PluginSet = cubasePluginSet;
            this.Text = PluginSet.Name;
            this.SubItems.Add(string.Join(", ", this.PluginSet.Plugins.Select(x => x.Name)));
        }
    }
}
