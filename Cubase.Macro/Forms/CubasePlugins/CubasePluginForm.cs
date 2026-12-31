using Cubase.Macro.Forms.CubasePlugins.InsertPluginSet;
using Cubase.Macro.Forms.CubasePlugins.NewPluginSet;
using Cubase.Macro.Forms.CubasePlugins.ViewPluginSets;
using Cubase.Macro.Services.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Cubase.Macro.Forms.CubasePlugins
{
    public partial class CubasePluginForm : Form
    {
        private readonly IServiceProvider serviceProvider;

        private ICubasePluginService cubasePluginService;

        public CubasePluginForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.Text = "Cubase Plugin Management";
            Application.SetColorMode(SystemColorMode.Dark);
            this.serviceProvider = serviceProvider;
            this.cubasePluginService = serviceProvider.GetService<ICubasePluginService>();
            this.NewPluginSet.Enabled = this.cubasePluginService.IsCubaseActive();
            this.NewPluginSet.Click += NewPluginSet_Click;
            this.ViewPluginSets.Click += ViewPluginSets_Click;
            this.LoadPluginViewer();
        }

        private void LoadPluginViewer()
        {
            var viewPluginsControl = new ViewPluginsControl(this.cubasePluginService, this, this.OnActionEvent);
            this.LoadControl(viewPluginsControl);
        }

        private void ViewPluginSets_Click(object? sender, EventArgs e)
        {
            this.LoadPluginViewer();
        }

        private void OnActionEvent(CubasePluginSetCommand command)
        {
            switch (command.Command)
            {
                case CubasePluginSetAction.InsertToTrack:
                    var insertControl = new InsertPluginSetControl(this.cubasePluginService, command.PluginSet);
                    this.LoadControl(insertControl);
                    break;
            }
        }

        private void NewPluginSet_Click(object? sender, EventArgs e)
        {
            var newPluginControl = new NewPluginSetControl(this.cubasePluginService);
            this.LoadControl(newPluginControl);
        }

        private void LoadControl(Control cntrl)
        {
            this.ControlPanel.Controls.Clear();
            cntrl.Dock = DockStyle.Fill;
            this.ControlPanel.Controls.Add(cntrl);
        }
    }
}
