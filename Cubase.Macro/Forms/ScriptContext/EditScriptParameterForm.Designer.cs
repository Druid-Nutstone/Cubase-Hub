namespace Cubase.Macro.Forms.ScriptContext
{
    partial class EditScriptParameterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            ParameterInput = new TextBox();
            ButtonOK = new Button();
            ButtonClose = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(23, 21);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "Parameter";
            // 
            // ParameterInput
            // 
            ParameterInput.Location = new Point(27, 41);
            ParameterInput.Name = "ParameterInput";
            ParameterInput.Size = new Size(155, 27);
            ParameterInput.TabIndex = 1;
            // 
            // ButtonOK
            // 
            ButtonOK.Location = new Point(180, 41);
            ButtonOK.Name = "ButtonOK";
            ButtonOK.Size = new Size(44, 29);
            ButtonOK.TabIndex = 2;
            ButtonOK.Text = "OK";
            ButtonOK.UseVisualStyleBackColor = true;
            // 
            // ButtonClose
            // 
            ButtonClose.Location = new Point(223, 0);
            ButtonClose.Name = "ButtonClose";
            ButtonClose.Size = new Size(32, 29);
            ButtonClose.TabIndex = 3;
            ButtonClose.Text = "X";
            ButtonClose.UseVisualStyleBackColor = true;
            // 
            // EditScriptParameterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(255, 92);
            Controls.Add(ButtonClose);
            Controls.Add(ButtonOK);
            Controls.Add(ParameterInput);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditScriptParameterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit parameter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox ParameterInput;
        private Button ButtonOK;
        private Button ButtonClose;
    }
}