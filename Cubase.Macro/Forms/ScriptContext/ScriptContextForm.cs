using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Main.Buttons;

namespace Cubase.Macro.Forms.ScriptContext
{
    public partial class ScriptContextForm : Form
    {
        public ScriptContextForm(IServiceProvider serviceProvider,
                                 MacroButton macroButton,
                                 List<CubaseKeyCommand> scripts)
        {
            Application.SetColorMode(SystemColorMode.Dark);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(macroButton.PointToScreen(Point.Empty).X + macroButton.Width, macroButton.PointToScreen(Point.Empty).Y);
            InitializeComponent();
            this.KeyPreview = true;
            var scriptContextControl = new ScriptContextControl(scripts, serviceProvider, macroButton, this)
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(scriptContextControl);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

    }
}
