using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Main.Buttons;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Scripts.Parameters;
using Microsoft.Extensions.DependencyInjection;

namespace Cubase.Macro.Forms.ScriptContext
{
    public partial class ScriptContextControl : UserControl
    {
        private readonly IServiceProvider serviceProvider;

        private readonly ScriptContextForm? scriptContextForm;

        private IScriptParameterService scriptParameterService;

        private ScriptParametersListView scriptListView;

        private IScriptLoader scriptLoader;

        private List<CubaseKeyCommand> scripts;

        private List<ScriptInfo> scriptList = new List<ScriptInfo>();

        private readonly MacroButton macroButton;

        public ScriptContextControl(List<CubaseKeyCommand> scripts,
                                   IServiceProvider serviceProvider,
                                   MacroButton macroButton,
                                   ScriptContextForm? scriptContextForm)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.macroButton = macroButton;
            this.scripts = scripts;
            this.scriptContextForm = scriptContextForm;
            this.scriptParameterService = this.serviceProvider.GetService<IScriptParameterService>();
            this.scriptLoader = this.serviceProvider.GetService<IScriptLoader>();
            this.CloseButton.Click += CloseButton_Click;
            this.Initialise();
        }

        private void Initialise()
        {
            this.MacroName.Text = $"{this.macroButton.Text} Parameters";
            this.ParameterContentPanel.Controls.Clear();
            this.scriptListView = new ScriptParametersListView(OnScriptParameterChanged);
            this.ParameterContentPanel.Controls.Add(scriptListView);
            foreach (var script in this.scripts)
            {
                if (!string.IsNullOrEmpty(script.ScriptPath))
                {
                    var scriptInfo = this.scriptLoader.GetScriptFromFile(script.ScriptPath, (e) => { });
                    foreach (var param in scriptInfo.Parameters)
                    {
                        if (this.scriptParameterService.HaveParameter(param.Name))
                        {
                            param.Value = this.scriptParameterService.GetParameter(param.Name).Value;
                        }
                        else
                        {
                            this.scriptParameterService.AddFromScriptParameter(param);
                        }
                    }
                    this.scriptList.Add(scriptInfo);
                }
            }
            this.PopulateParameters();
        }

        private void PopulateParameters()
        {
            this.scriptListView.Clear();
            foreach (var script in this.scriptList)
            {
                this.scriptListView.AddScript(script);
            }
        }

        private void OnScriptParameterChanged(ScriptInfo scriptInfo)
        {
            foreach (var parameter in scriptInfo.Parameters)
            {
                this.scriptParameterService?.AddParameter(parameter.Name, parameter.Value, parameter.isPersisted, scriptInfo.Name);
                if (parameter.isPersisted)
                {
                    this.scriptParameterService.Save();
                }
            }
            this.PopulateParameters();
        }

        private void CloseButton_Click(object? sender, EventArgs e)
        {
            this.scriptContextForm?.Close();
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (e.KeyChar == (char)Keys.Escape)
            {
                this.scriptContextForm?.Close();
            }
            ;
        }
    }
}
