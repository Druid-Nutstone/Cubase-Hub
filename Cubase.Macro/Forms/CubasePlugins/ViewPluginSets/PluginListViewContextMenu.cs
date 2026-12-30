using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.CubasePlugins.ViewPluginSets
{
    public class PluginListViewContextMenu : ContextMenuStrip
    {
        public PluginListViewContextMenu(PluginSetListView listView, Action<CubasePluginSetCommand> actionEvent)
        {
            this.Items.Add(new InsertPluginMenu(listView, actionEvent));
        }
    }

    public class BasePluginContextMenu : ToolStripMenuItem
    {
        protected PluginSetListView ListView { get; set; }

        protected Action<CubasePluginSetCommand> ActionEvent { get; set; }

        public BasePluginContextMenu(PluginSetListView listView, Action<CubasePluginSetCommand> actionEvent)
        {
            this.ListView = listView;
            this.ActionEvent = actionEvent;
        }

        protected CubasePluginSet? GetPluginSet()
        {
            if (this.ListView.SelectedItems.Count == 1)
            {
                return (ListView.SelectedItems[0] as PluginSetListViewItem).PluginSet;
            }
            return null;
        }

    }

    public class InsertPluginMenu : BasePluginContextMenu
    {
        public InsertPluginMenu(PluginSetListView listView, Action<CubasePluginSetCommand> actionEvent) : base(listView, actionEvent)
        {
            this.Text = "Insert Plugin(s) To Track";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            var pluginSet = GetPluginSet();
            if (pluginSet != null)
            {
                this.ActionEvent.Invoke(CubasePluginSetCommand.Create(pluginSet, CubasePluginSetAction.InsertToTrack));
            }
        }
    }
}
