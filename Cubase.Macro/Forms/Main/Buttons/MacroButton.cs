using Cubase.Macro.Common.Models;
using Timer = System.Windows.Forms.Timer;

namespace Cubase.Macro.Forms.Main.Buttons
{
    public class MacroButton : Button
    {
        private Action<CubaseMacro, MacroButton, MouseButtons> OnMacroClicked;

        private CubaseMacro Macro;

        private System.Windows.Forms.Timer? animate;

        private Color[] borderColours = new Color[] { Color.DarkGreen, Color.White };

        public MacroButton(CubaseMacro macro, Action<CubaseMacro, MacroButton, MouseButtons> OnMacroClicked) : base()
        {
            this.Macro = macro;
            this.OnMacroClicked = OnMacroClicked;
            this.Text = macro.Title;
            this.Dock = DockStyle.Fill;
            this.SetColoursAndTitle();
            this.Font = new Font(this.Font.FontFamily, this.Font.Size, FontStyle.Bold);
            this.Cursor = Cursors.Hand;
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 1;
        }


        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            this.OnMacroClicked?.Invoke(this.Macro, this, mevent.Button);
            this.FlatStyle = FlatStyle.Flat;
        }


        public void SetBlockCursor()
        {
            this.Cursor = Cursors.WaitCursor;
            this.Enabled = false;
            this.Update();
        }

        public void SetDefaultCursor()
        {
            this.Cursor = Cursors.Hand;
            this.Enabled = true;
            this.Update();
        }

        public void SetScriptNonToggleStateExecutionColourAndText()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(SetScriptNonToggleStateExecutionColourAndText));
                return;
            }

            var existingBackColour = Color.FromArgb(Macro.BackgroundColourARGB);

            // Lighten instead of halving so the change is clearly visible while staying opaque (255)
            int r = Math.Min(255, existingBackColour.R + 70);
            int g = Math.Min(255, existingBackColour.G + 70);
            int b = Math.Min(255, existingBackColour.B + 70);

            this.BackColor = Color.FromArgb(255, r, g, b);
            this.ForeColor = Color.DarkRed;


            // Avoid stacking duplicate "Running .." lines if called again
            string baseText = this.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0];
            this.Text = $"{baseText}{Environment.NewLine}Running ..";

            this.Update();
        }

        public void SetColoursAndTitle()
        {
            if (this.Macro.ToggleState == CubaseMacroToggleState.On)
            {
                this.BackColor = Color.FromArgb(this.Macro.ToggleBackgroundColourARGB);
                this.ForeColor = Color.FromArgb(this.Macro.ToggleForegroundColourARGB);
                this.Text = this.Macro.TitleToggle;
                this.animate = new Timer() { Interval = 500 };
                var colourIndex = 0;
                this.animate.Tick += (s, e) =>
                {
                    if (this.Macro.ToggleState != CubaseMacroToggleState.On)
                    {
                        this.animate.Stop();
                        this.animate.Dispose();
                        this.animate = null;
                        this.FlatAppearance.BorderColor = Color.FromArgb(this.Macro.BackgroundColourARGB);
                        return;
                    }
                    this.FlatAppearance.BorderColor = this.borderColours[colourIndex];
                    this.Update();
                    colourIndex = colourIndex == 0 ? 1 : 0;
                };
                animate.Start();
            }
            else
            {
                this.animate?.Stop();
                this.animate?.Dispose();
                this.animate = null;
                this.BackColor = Color.FromArgb(this.Macro.BackgroundColourARGB);
                this.ForeColor = Color.FromArgb(this.Macro.ForegroundColourARGB);
                this.Text = this.Macro.Title;
            }
            this.FlatAppearance.MouseOverBackColor = this.BackColor;
            this.FlatAppearance.MouseDownBackColor = this.BackColor;
            this.FlatAppearance.BorderColor = this.BackColor;
        }
    }
}
