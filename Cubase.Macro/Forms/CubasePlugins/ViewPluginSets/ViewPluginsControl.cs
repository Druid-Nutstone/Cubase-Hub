using Cubase.Macro.Models;
using Cubase.Macro.Services.Plugins;

namespace Cubase.Macro.Forms.CubasePlugins.ViewPluginSets
{
    public partial class ViewPluginsControl : UserControl
    {
        private readonly ICubasePluginService cubasePluginService;

        private PluginSetListView listView;

        private CubasePluginForm mainForm;

        private CubasePluginIndexCollection pluginSets;

        public ViewPluginsControl(ICubasePluginService cubasePluginService,
                                  CubasePluginForm mainForm,
                                  Action<CubasePluginSetCommand> actionEvent)
        {
            InitializeComponent();
            this.cubasePluginService = cubasePluginService;
            this.listView = new PluginSetListView(actionEvent);
            this.LoadPanel(this.listView);
            this.pluginSets = this.cubasePluginService.GetPlugins();
            this.PopulateListView();
            this.PopulatePluginFilter();
            this.mainForm = mainForm;
        }

        private void PopulatePluginFilter()
        {
            this.FilterPlugins.Items.Clear();
            this.FilterPlugins.Items.AddRange(this.pluginSets.SelectMany(x => x.Plugins)
                           .Select(x => x.Name).Distinct().ToArray());
            this.FilterPlugins.SelectedIndexChanged += FilterPlugins_SelectedIndexChanged;
            this.ClearFilter.Click += ClearFilter_Click;
        }

        private void ClearFilter_Click(object? sender, EventArgs e)
        {
            this.FilterPlugins.SelectedIndex = -1;
        }



        private void FilterPlugins_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (this.FilterPlugins.SelectedIndex == -1)
            {
                this.PopulateListView(null);
            }
            else
            {
                this.PopulateListView(this.FilterPlugins.SelectedItem.ToString());
            }
        }

        private void PopulateListView(string? pluginName = null)
        {
            if (string.IsNullOrEmpty(pluginName))
            {
                this.listView.ShowPlugins(this.pluginSets.ToList());
            }
            else
            {
                this.listView.ShowPlugins(this.pluginSets.Where(x => x.Plugins
                                                                      .Any(x => x.Name == pluginName))
                    .ToList());
            }

        }

        private void LoadPanel(Control cntrl)
        {
            this.MainPanel.Controls.Clear();
            cntrl.Dock = DockStyle.Fill;
            this.MainPanel.Controls.Add(cntrl);
        }
    }
}
