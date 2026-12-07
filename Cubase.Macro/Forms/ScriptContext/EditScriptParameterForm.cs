using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Forms.ScriptContext
{
    public partial class EditScriptParameterForm : Form
    {
        public ScriptMetaDataParameter Parameter { get; }

        public EditScriptParameterForm(ScriptMetaDataParameter scriptMetaDataParameter)
        {
            this.Parameter = scriptMetaDataParameter;
            Application.SetColorMode(SystemColorMode.Dark);
            InitializeComponent();
            this.ParameterInput.Text = scriptMetaDataParameter.Value.ToString();
            this.ParameterInput.TextChanged += ParameterInput_TextChanged;
            this.ButtonOK.Click += ButtonOK_Click;
            this.ButtonClose.Click += ButtonClose_Click;
        }

        private void ButtonClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ButtonOK_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ParameterInput_TextChanged(object? sender, EventArgs e)
        {
            if (this.Parameter.Value != null)
            {
                var paramType = this.Parameter.Value.GetType();

                if (this.Parameter.Value is double varDouble)
                {
                    if (double.TryParse(this.ParameterInput.Text, out var asDouble))
                    {
                        this.Parameter.Value = asDouble;
                    }
                }
                else if (this.Parameter.Value is int varInt)
                {
                    if (int.TryParse(this.ParameterInput.Text, out var asInt))
                    {
                        this.Parameter.Value = asInt;
                    }
                }
                else
                {
                    this.Parameter.Value = this.ParameterInput.Text;
                }

            }
        }
    }
}
