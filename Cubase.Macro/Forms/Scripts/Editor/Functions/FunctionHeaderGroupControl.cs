namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    public partial class FunctionHeaderGroupControl : UserControl
    {
        public FunctionHeaderGroupControl(string headerLabel)
        {
            InitializeComponent();

            AutoSize = false;
            MinimumSize = new Size(0, 30);
            MaximumSize = new Size(4096, 30);
            Size = new Size(200, 30);

            BackColor = Color.FromArgb(52, 58, 70);
            ForeColor = Color.FromArgb(245, 247, 250);
            Padding = new Padding(6, 4, 6, 4);

            HeaderLabel.AutoSize = false;
            HeaderLabel.Dock = DockStyle.Fill;
            HeaderLabel.TextAlign = ContentAlignment.MiddleCenter;
            HeaderLabel.Font = new Font(Font.FontFamily, Font.Size, FontStyle.Bold);
            HeaderLabel.ForeColor = ForeColor;
            HeaderLabel.BackColor = Color.Transparent;
            HeaderLabel.Text = headerLabel;
        }
    }
}
