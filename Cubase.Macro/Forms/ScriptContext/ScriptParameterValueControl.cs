using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Forms.ScriptContext
{
    public partial class ScriptParameterValueControl : UserControl
    {

        private ScriptMetaDataParameter? parameter;
        private ScriptInfo? scriptInfo;
        private Action<ScriptInfo> scriptInfoAction;



        public ScriptParameterValueControl()
        {
            InitializeComponent();
        }

        public void Initialise(ScriptMetaDataParameter? parameter,
                                             ScriptInfo? scriptInfo,
                                             Action<ScriptInfo> scriptInfoAction)
        {
            this.parameter = parameter;
            this.scriptInfo = scriptInfo;
            this.scriptInfoAction = scriptInfoAction;

            if (parameter?.Value?.GetType() == typeof(bool))
            {
                LoadBool();
            }
            if (parameter?.Value?.GetType() == typeof(string))
            {
                LoadString();
            }
            if (parameter?.Value?.GetType() == typeof(int))
            {
                LoadInt();
            }
            if (parameter?.Value?.GetType() == typeof(double))
            {
                LoadDouble();
            }
        }

        private void LoadString()
        {
            this.Controls.Clear();
            var textBox = new TextBox()
            {
                Text = (string)this.parameter?.Value,
                Dock = DockStyle.Fill
            };
            textBox.TextChanged += (sender, e) =>
            {
                if (this.parameter != null)
                {
                    this.parameter.Value = textBox.Text;
                    this.scriptInfoAction?.Invoke(this.scriptInfo);
                }
            };
            LoadValueControl(textBox);
        }

        private void LoadBool()
        {
            this.Controls.Clear();
            var boolControl = new CheckBox()
            {
                Text = "Yes/No",
                Checked = (bool)this.parameter?.Value,
                AutoSize = true,
            };
            boolControl.CheckedChanged += (sender, e) =>
            {
                if (this.parameter != null)
                {
                    this.parameter.Value = boolControl.Checked;
                    this.scriptInfoAction?.Invoke(this.scriptInfo);
                }
            };
            LoadValueControl(boolControl);

        }

        private void LoadInt()
        {
            this.Controls.Clear();
            var numericUpDown = new NumericUpDown()
            {
                Value = (int)this.parameter?.Value,
                Dock = DockStyle.Fill
            };
            numericUpDown.ValueChanged += (sender, e) =>
            {
                if (this.parameter != null)
                {
                    this.parameter.Value = (int)numericUpDown.Value;
                    this.scriptInfoAction?.Invoke(this.scriptInfo);
                }
            };
            LoadValueControl(numericUpDown);
        }

        private void LoadDouble()
        {
            this.Controls.Clear();
            var numericUpDown = new NumericUpDown()
            {
                Value = (decimal)(double)this.parameter?.Value,
                Dock = DockStyle.Fill
            };
            numericUpDown.ValueChanged += (sender, e) =>
            {
                if (this.parameter != null)
                {
                    this.parameter.Value = (double)numericUpDown.Value;
                    this.scriptInfoAction?.Invoke(this.scriptInfo);
                }
            };
            LoadValueControl(numericUpDown);
        }


        private void LoadValueControl(Control cntrl)
        {
            this.Controls.Clear();
            cntrl.Dock = DockStyle.Fill;
            this.Controls.Add(cntrl);
        }
    }
}
