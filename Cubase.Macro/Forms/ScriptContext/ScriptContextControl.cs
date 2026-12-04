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

        private readonly List<CubaseKeyCommand> macroScripts;

        private IScriptParameterService scriptParameterService;

        private readonly MacroButton macroButton;

        public ScriptContextControl(List<CubaseKeyCommand> scripts,
                                   IServiceProvider serviceProvider,
                                   MacroButton macroButton,
                                   ScriptContextForm? scriptContextForm)
        {
            InitializeComponent();
            this.macroScripts = scripts;
            this.serviceProvider = serviceProvider;
            this.macroButton = macroButton;
            this.scriptContextForm = scriptContextForm;
            this.scriptParameterService = this.serviceProvider.GetService<IScriptParameterService>();
            this.CloseButton.Click += CloseButton_Click;
            this.Initialise();
        }

        private void Initialise()
        {
            this.MacroName.Text = $"{this.macroButton.Text} Parameters";
            this.ParameterContentPanel.Controls.Clear();
            var scriptTable = new ScriptContextTableLayout(this.OnScriptParameterChanged, this.scriptParameterService);
            this.ParameterContentPanel.Controls.Add(scriptTable);
            var scriptLoader = this.serviceProvider.GetService<IScriptLoader>();
            foreach (var scriptName in this.macroScripts)
            {
                if (!string.IsNullOrEmpty(scriptName.ScriptPath))
                {
                    var scriptInfo = scriptLoader?.GetScriptFromFile(scriptName.ScriptPath, (e) => { });

                    scriptTable.AddScript(scriptInfo);
                }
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
