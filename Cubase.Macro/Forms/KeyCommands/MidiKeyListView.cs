using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Forms.KeyCommands
{
    public class MidiKeyListView : ListView
    {
        public MidiKeyListView() : base()
        {
            this.Dock = DockStyle.Fill;
            this.View = View.Details;
            this.DoubleBuffered = true;
            this.FullRowSelect = true;
            this.MultiSelect = false;
            this.AddHeader("Category");
            this.AddHeader("Command");
            this.AddHeader("Description");
            this.ContextMenuStrip = new MidiCommandContentMenuStrip(this);
        }

        private void AddHeader(string text)
        {
            this.Columns.Add(text);
        }

        public void PopulateKeys(List<MidiKey> midiKeys)
        {
            this.Items.Clear();
            foreach (var key in midiKeys)
            {
                this.Items.Add(new MidiKeyListViewItem(key));
            }
            this.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            this.Columns[this.Columns.Count - 1].Width = -2;
        }
    }

    public class MidiKeyListViewItem : ListViewItem
    {
        public MidiKey Key { get; set; }

        public MidiKeyListViewItem(MidiKey key)
        {
            this.Key = key;
            this.Text = key.Category;
            this.SubItems.Add(key.Command);
            this.SubItems.Add(key.Description);
        }
    }

    public class MidiCommandContentMenuStrip : ContextMenuStrip
    {
        public MidiCommandContentMenuStrip(MidiKeyListView listView)
        {
            this.Items.Add(new CopyMidiCommand(listView));
        }
    }

    public class CopyMidiCommand : ToolStripMenuItem
    {
        private MidiKeyListView listView;

        public CopyMidiCommand(MidiKeyListView midiKeyListView)
        {
            this.Text = "Copy For Javascript";
            this.listView = midiKeyListView;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (this.listView.SelectedItems.Count > 0)
            {
                var itemToCopy = (MidiKeyListViewItem)this.listView.SelectedItems[0];
                var textToCopy = $"name: \"{itemToCopy.Key.Command}\", channel: 0, note: 0, category: \"{itemToCopy.Key.Category}\", command: \"{itemToCopy.Key.Command}\"";
                Clipboard.SetText("{" + textToCopy + "},");
            }
        }
    }
}
