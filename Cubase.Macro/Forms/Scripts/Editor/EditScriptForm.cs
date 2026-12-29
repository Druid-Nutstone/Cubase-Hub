using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Scripts.Editor;
using Cubase.Macro.Models;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Scripts.MainService;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.IO;
using ScriptParameter = Cubase.Macro.Models.ScriptParameter;

namespace Cubase.Macro.Forms.Scripts
{
    public partial class EditScriptForm : Form
    {
        private const int WM_SETREDRAW = 0x000B;

        private readonly IServiceProvider serviceProvider;

        private readonly IScriptService scriptService;

        private ScriptEditorControl editorControl;

        private FunctionHelperControl functionHelperControl;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ScriptInfo Script { get; set; }

        public EditScriptForm(IServiceProvider serviceProvider)
        {
            Application.SetColorMode(SystemColorMode.Dark);
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.serviceProvider = serviceProvider;
            this.scriptService = serviceProvider.GetService<IScriptService>();
            this.Text = "Edit Cubase Script";
            var menu = new EditScriptMenu(this.MainMenu, serviceProvider, this);
            this.Initialise();
        }

        private static void SetRedraw(Control control, bool enabled)
        {
            if (!control.IsHandleCreated) return;
            SendMessage(control.Handle, WM_SETREDRAW, enabled ? (IntPtr)1 : IntPtr.Zero, IntPtr.Zero);
            if (enabled)
            {
                control.Refresh();
            }
        }

        private void Initialise()
        {
            this.editorControl = new ScriptEditorControl(this.serviceProvider)
            {
                Dock = DockStyle.Fill
            };
            this.MainPanel.Controls.Clear();
            this.MainPanel.Controls.Add(this.editorControl);
            this.functionHelperControl = new FunctionHelperControl(this.serviceProvider, this.editorControl, this.OnFunctionSelected);
            this.FunctionPanel.Controls.Clear();
            this.FunctionPanel.Controls.Add(this.functionHelperControl);
        }

        private void OnFunctionSelected(ScriptFunctionModel scriptFunction)
        {
            var functionTail = scriptFunction.Parameters.Count == 0 ? "()"
                                                                    : BuildParameters(scriptFunction.Parameters);
            var functionToInsert = $"{scriptFunction.Name}{functionTail}";
            this.editorControl.InsertFunction(functionToInsert);
        }

        private string BuildParameters(List<ScriptParameter> scriptParameters)
        {
            var startTail = "(";
            foreach (var param in scriptParameters)
            {
                startTail += param.Name + ",";
            }
            return startTail.Substring(0, startTail.Length - 1) + ")";
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (this.Script != null)
            {
                this.Text = $"Edit Script - {Path.GetFileNameWithoutExtension(this.Script.ScriptPath)}";
                this.LoadScript(File.ReadAllText(this.Script.ScriptPath));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            var functionalPanelWidth = this.Width / 4;
            this.FunctionPanel.Width = functionalPanelWidth;
        }

        private void LoadScript(string scriptText)
        {
            this.SuspendLayout();
            SetRedraw(this, false);
            try
            {
                this.functionHelperControl.LoadFunctions(scriptText);
                this.editorControl.LoadScript(scriptText);
            }
            finally
            {
                SetRedraw(this, true);
                this.ResumeLayout(performLayout: true);
            }
        }

        public void OpenScript()
        {
            var fileOpen = new OpenFileDialog()
            {
                InitialDirectory = CubaseMacroConstants.ScriptFolder,
                Filter = $"Cubase Script (*{CubaseMacroConstants.NutstoneCubaseScript})|*{CubaseMacroConstants.NutstoneCubaseScript}",
                AddExtension = true,
            };
            if (fileOpen.ShowDialog() == DialogResult.OK)
            {

                this.Text = $"Edit Script - {Path.GetFileNameWithoutExtension(fileOpen.FileName)}";
                var content = File.ReadAllText(fileOpen.FileName);
                this.LoadScript(content);
            }
        }

        public void SaveScript()
        {
            var scriptName = IsValidScript();
            if (!string.IsNullOrEmpty(scriptName))
            {
                var fileSaveAs = new SaveFileDialog()
                {
                    InitialDirectory = CubaseMacroConstants.ScriptFolder,
                    Filter = $"Cubase Script (*{CubaseMacroConstants.NutstoneCubaseScript})|*{CubaseMacroConstants.NutstoneCubaseScript}",
                    AddExtension = true,
                    OverwritePrompt = true,
                    FileName = scriptName
                };
                if (fileSaveAs.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(fileSaveAs.FileName, this.editorControl.GetScriptContent());
                }
            }
        }

        private string? IsValidScript()
        {
            try
            {
                var script = this.editorControl.GetScriptContent();
                var macroParser = new MacroParser(new LexParser().Parse(script));
                var metaData = macroParser.ParseScriptMetaData((err) =>
                {
                    MessageBox.Show($"Error parsing script. {err}");
                });
                if (metaData != null)
                {
                    if (string.IsNullOrEmpty(metaData.Name))
                    {
                        MessageBox.Show("There is no NAME specified in the script");
                        return null;
                    }
                    if (string.IsNullOrEmpty(metaData.Description))
                    {
                        MessageBox.Show("There is no Description specified in the script");
                        return null;
                    }
                    return metaData.Name;
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error parsing script {ex.Message}");
                return null;
            }

        }
    }
}
