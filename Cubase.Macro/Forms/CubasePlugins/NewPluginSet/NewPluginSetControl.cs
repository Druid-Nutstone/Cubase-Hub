using Cubase.Macro.Models;
using Cubase.Macro.Services.Plugins;

namespace Cubase.Macro.Forms.CubasePlugins.NewPluginSet
{
    public partial class NewPluginSetControl : UserControl
    {
        private readonly ICubasePluginService cubasePluginService;

        public NewPluginSetControl(ICubasePluginService cubasePluginService)
        {
            InitializeComponent();
            this.cubasePluginService = cubasePluginService;
            this.InitialiseControls();
            this.CreateButtonSet.Click += CreateButtonSet_Click;
        }

        private void CreateButtonSet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.PluginSetName.Text) ||
                                     this.PluginSetTrack.SelectedIndex == -1)
            {
                MessageBox.Show("Both name and track are required");
                return;
            }

            var pluginOptions = new CubasePluginOptions()
            {
                PluginSetName = this.PluginSetName.Text,
                TrackName = this.PluginSetTrack.SelectedItem.ToString()
            };

            this.cubasePluginService.SavePluginSet(pluginOptions, (err) =>
            {
                MessageBox.Show(err);
            }, this.SetStatus);
            this.SetStatus("Complete");
            this.PluginSetTrack.SelectedIndex = -1;
            this.PluginSetName.Text = string.Empty;
        }

        private void InitialiseControls()
        {
            this.PluginSetTrack.Items.AddRange(this.cubasePluginService
                                     .GetTrackNames().ToArray());

        }

        private void SetStatus(string status)
        {

            if (InvokeRequired)
            {
                Invoke(() => SetStatus(status));
                return;
            }

            this.StatusLabel.Text = status;
            this.StatusLabel.Update();
        }
    }
}
