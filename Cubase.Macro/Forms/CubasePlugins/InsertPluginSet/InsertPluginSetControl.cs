using Cubase.Macro.Models;
using Cubase.Macro.Services.Plugins;

namespace Cubase.Macro.Forms.CubasePlugins.InsertPluginSet
{
    public partial class InsertPluginSetControl : UserControl
    {
        private readonly ICubasePluginService cubasePluginService;

        private InsertPluginListView pluginListView;

        private CubasePluginSet pluginSet;

        public InsertPluginSetControl(ICubasePluginService cubasePluginService, CubasePluginSet pluginSet)
        {
            InitializeComponent();
            this.cubasePluginService = cubasePluginService;
            this.pluginSet = pluginSet;
            this.PluginSetName.Text = pluginSet.Name;
            this.InitialiseControls();
        }

        private void InitialiseControls()
        {
            this.PluginSetName.Text = this.pluginSet.Name;
            this.InsertTrack.Items.Clear();
            this.InsertTrack.Items.AddRange(this.cubasePluginService.GetTrackNames().ToArray());
            this.pluginListView = new InsertPluginListView();
            this.pluginListView.PopulatePlugins(this.pluginSet);
            this.LoadPluginControl(this.pluginListView, "Plugins To Include");
            this.StartInsert.Click += StartInsert_Click;
        }

        private void StartInsert_Click(object? sender, EventArgs e)
        {
            var selectedPlugins = this.pluginListView.GetPlugins();
            if (selectedPlugins.Count > 0 && this.InsertTrack.SelectedIndex > -1)
            {
                var messageListBox = new CubaseInsertListBox();
                this.LoadPluginControl(messageListBox, "Progress Messages");
                this.StartInsert.Enabled = false;
                var cubaseOptions = new CubasePluginOptions()
                {
                    PluginSetName = this.pluginSet.Name,
                    TrackName = this.InsertTrack.SelectedItem.ToString()
                };
                var result = this.cubasePluginService.InsertPlugins(cubaseOptions, selectedPlugins, (err) => { }, messageListBox.AddMessage);
                this.StartInsert.Enabled = true;
            }
            else
            {
                MessageBox.Show("Nothing to do !");
            }
        }

        private void LoadPluginControl(Control cntrl, string text)
        {
            this.PluginContainer.Controls.Clear();
            this.PluginContainer.Text = text;
            cntrl.Dock = DockStyle.Fill;
            this.PluginContainer.Controls.Add(cntrl);
        }


    }
}
