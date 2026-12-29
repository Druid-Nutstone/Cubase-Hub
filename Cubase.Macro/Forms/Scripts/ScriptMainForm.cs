using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Scripts.Functions;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.IO;

namespace Cubase.Macro.Forms.Scripts
{
    public partial class ScriptMainForm : Form
    {
        private readonly IServiceProvider serviceProvider;

        private ScriptIndexControl scriptIndex;

        private IScriptLoader scriptLoader;

        public ScriptMainForm(IServiceProvider serviceProvider)
        {
            Application.SetColorMode(SystemColorMode.Dark);
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.scriptLoader = this.serviceProvider.GetService<IScriptLoader>();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cubase Scripts";
            this.Initialise();
        }

        private void Initialise()
        {
            this.NewScript.Click += NewScript_Click;
            this.OpenScript.Click += OpenScript_Click;
            this.ImportScript.Click += ImportScript_Click;
            this.OpenScriptFolder.Click += OpenScriptFolder_Click;
            this.RefreshScripts.Click += RefreshScripts_Click;
            this.scriptIndex = new ScriptIndexControl(this.serviceProvider);
            this.MainPanel.Controls.Clear();
            this.MainPanel.Controls.Add(this.scriptIndex);
            this.scriptIndex.Initialise();

        }

        private void RefreshScripts_Click(object? sender, EventArgs e)
        {
            this.scriptIndex.Initialise();
        }

        private void OpenScriptFolder_Click(object? sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{CubaseMacroConstants.ScriptFolder}\"",
                UseShellExecute = true
            });
        }

        private void ImportScript_Click(object? sender, EventArgs e)
        {
            var openFile = new OpenFileDialog()
            {
                Filter = $"Cubase Script (*{CubaseMacroConstants.NutstoneCubaseScript})|*{CubaseMacroConstants.NutstoneCubaseScript}"
            };
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                var fileName = Path.GetFileName(openFile.FileName);
                var targetFile = Path.Combine(CubaseMacroConstants.ScriptFolder, fileName);
                File.Copy(openFile.FileName, targetFile, true);
                MessageBox.Show($"File copied to {targetFile}");
            }
        }

        private void OpenScript_Click(object? sender, EventArgs e)
        {
            var fileOpen = new OpenFileDialog()
            {
                InitialDirectory = CubaseMacroConstants.ScriptFolder,
                Filter = $"Cubase Script (*{CubaseMacroConstants.NutstoneCubaseScript})|*{CubaseMacroConstants.NutstoneCubaseScript}",
                AddExtension = true,
            };
            if (fileOpen.ShowDialog() == DialogResult.OK)
            {
                var scriptInfo = this.scriptLoader.GetScriptFromFile(fileOpen.FileName, (err) => { });
                EditScriptForm? newScriptForm = this.serviceProvider.GetService<EditScriptForm>();
                newScriptForm.Script = scriptInfo;
                newScriptForm.Show();
            }
        }

        private void NewScript_Click(object? sender, EventArgs e)
        {
            var newScriptForm = this.serviceProvider.GetService<EditScriptForm>();
            newScriptForm.Show();
        }
    }
}
