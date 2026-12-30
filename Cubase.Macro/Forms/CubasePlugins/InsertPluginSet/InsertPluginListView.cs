using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.CubasePlugins.InsertPluginSet
{
    public class InsertPluginListView : ListView
    {
        public InsertPluginListView() : base()
        {
            this.View = View.Details;
            this.MultiSelect = true;
            this.FullRowSelect = true;
            this.CheckBoxes = true;
            this.AddHeader("Select/Deselect");
        }

        public void AddHeader(string name)
        {
            this.Columns.Add(name);
        }

        private void ResizeColumnsToFill()
        {
            //if (!this.IsHandleCreated) return;
            this.Columns[0].Width = this.ClientSize.Width;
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

        public void PopulatePlugins(CubasePluginSet pluginSet)
        {
            this.Items.Clear();
            foreach (var plugin in pluginSet.Plugins)
            {
                this.Items.Add(new InsertPluginListViewItem(plugin));
            }
            ResizeColumnsToFill();
        }

        public List<CubasePluginEntry> GetPlugins()
        {
            var plugins = new List<CubasePluginEntry>();
            foreach (var selected in this.CheckedItems)
            {
                var item = (InsertPluginListViewItem)selected;
                if (item.Checked)
                {
                    plugins.Add(item.Plugin);
                }
            }
            return plugins;
        }

        public class InsertPluginListViewItem : ListViewItem
        {
            public CubasePluginEntry Plugin { get; set; }

            public InsertPluginListViewItem(CubasePluginEntry pluginEntry)
            {
                this.Checked = true;
                this.Plugin = pluginEntry;
                this.Text = pluginEntry.Name;
            }
        }
    }
}
