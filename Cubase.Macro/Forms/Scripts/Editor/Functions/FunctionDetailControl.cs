using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    public partial class FunctionDetailControl : UserControl
    {
        private readonly ScriptFunctionModel scriptFunction;

        private Action<ScriptFunctionModel> OnFunctionSelected;

        private Action<ScriptFunctionModel> OnFunctionProperty;

        public FunctionDetailControl(ScriptFunctionModel scriptFunction, Action<ScriptFunctionModel> onSelected, Action<ScriptFunctionModel> onProperty)
        {
            this.scriptFunction = scriptFunction;
            InitializeComponent();
            this.OnFunctionSelected = onSelected;
            this.OnFunctionProperty = onProperty;

            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            FunctionName.AutoSize = false;
            FunctionName.Dock = DockStyle.Top;
            FunctionName.Cursor = Cursors.Hand;
            FunctionName.DoubleClick += FunctionName_DoubleClick;
            FunctionName.Click += FunctionName_Click;
            FunctionName.Font = new Font(Font, FontStyle.Bold);
            FunctionName.Text = scriptFunction.Name;

            FunctionDescription.AutoSize = false;
            FunctionDescription.Dock = DockStyle.Top;
            FunctionDescription.Font = new Font(Font.FontFamily, Math.Max(7.5f, Font.Size - 1f), FontStyle.Regular);
            FunctionDescription.Text = scriptFunction.Description ?? string.Empty;

            UpdateWrapWidth(Width > 0 ? Width : 260);
        }

        private void FunctionName_Click(object? sender, EventArgs e)
        {
            this.OnFunctionProperty.Invoke(this.scriptFunction);
        }

        private void FunctionName_DoubleClick(object? sender, EventArgs e)
        {
            this.OnFunctionSelected.Invoke(this.scriptFunction);
        }

        public void UpdateWrapWidth(int controlWidth)
        {
            int innerWidth = Math.Max(32, controlWidth - Padding.Horizontal);

            FunctionName.Width = innerWidth;
            FunctionDescription.Width = innerWidth;

            FunctionName.Height = MeasureLabelHeight(FunctionName, innerWidth);
            FunctionDescription.Height = MeasureLabelHeight(FunctionDescription, innerWidth);

            Height = Padding.Vertical + FunctionName.Height + FunctionDescription.Height;
        }

        private static int MeasureLabelHeight(Label label, int width)
        {
            if (string.IsNullOrEmpty(label.Text))
                return TextRenderer.MeasureText("Ag", label.Font, new Size(width, int.MaxValue), TextFormatFlags.WordBreak).Height;

            Size proposed = new(width, int.MaxValue);
            return TextRenderer.MeasureText(label.Text, label.Font, proposed, TextFormatFlags.WordBreak).Height + 2;
        }
    }
}
