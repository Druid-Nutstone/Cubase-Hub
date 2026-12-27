using Cubase.Macro.Models;
using Cubase.Macro.Services.Scripts.MainService;
using Microsoft.Extensions.DependencyInjection;

namespace Cubase.Macro.Forms.Scripts.Editor
{
    public partial class ScriptEditorControl : UserControl
    {
        private IServiceProvider serviceProvider;

        private ScriptEditor editor;

        private IScriptService scriptRunner;


        public ScriptEditorControl(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.scriptRunner = serviceProvider.GetService<IScriptService>();
            this.Initialise();
        }

        private void Initialise()
        {
            this.editor = new ScriptEditor(this.serviceProvider, this.OnError, string.Empty)
            {
                Dock = DockStyle.Fill
            };
            this.MainPanel.Controls.Clear();
            this.MainPanel.Controls.Add(this.editor);
            this.RunScript.Click += RunScript_Click;
            this.NewScript.Click += NewScript_Click;
        }

        private void NewScript_Click(object? sender, EventArgs e)
        {
            this.editor.NewScript();
        }

        private void RunScript_Click(object? sender, EventArgs e)
        {
            this.OnMessage("Running Script ..");
            try
            {
                ScriptResult? scriptResult = null;
                if (this.SyntaxCheck.Checked)
                {
                    scriptResult = this.scriptRunner.DebugScript(this.GetScriptContent(), (err) =>
                    {
                        MessageBox.Show($"Script Failed. {Environment.NewLine} {err}");
                        this.OnError(err);
                    }, OnMessage);
                }
                else
                {
                    scriptResult = this.scriptRunner.RunScript(this.GetScriptContent(), (err) =>
                    {
                        MessageBox.Show($"Script Failed. {Environment.NewLine} {err}");
                        this.OnError(err);
                    }, OnMessage);
                }
                this.ScriptResult.InitialiseScriptResult(scriptResult);
            }
            catch (Exception ex)
            {
                this.OnError(ex.Message);
                MessageBox.Show($"Script exception! {ex.Message}");
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
        }

        private void OnError(string errText)
        {
            this.ScriptResult.UpdateMessage(errText, true);
        }

        private void OnMessage(string msgText)
        {
            this.ScriptResult.UpdateMessage(msgText, false);
        }

        public string GetScriptContent()
        {
            return this.editor.Text;
        }

        public void LoadScript(string scriptContent)
        {
            this.editor.LoadScriptText(scriptContent);
        }


        public void InsertFunction(string function)
        {
            this.editor.InsertText(function);
        }

        public void SetFunctions(ScriptFunctionModelCollection scriptFunctionModels)
        {
            this.editor.Functions = scriptFunctionModels;
        }
    }
}
