namespace Cubase.Macro.Forms.ScriptContext
{
    partial class ScriptContextParameterControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            ParameterName = new Label();
            label2 = new Label();
            label3 = new Label();
            ParameterScript = new Label();
            ScriptParameterValue = new ScriptParameterValueControl();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(23, 7);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // ParameterName
            // 
            ParameterName.AutoSize = true;
            ParameterName.Location = new Point(23, 35);
            ParameterName.Name = "ParameterName";
            ParameterName.Size = new Size(127, 20);
            ParameterName.TabIndex = 1;
            ParameterName.Text = "[Parameter name]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(257, 7);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 2;
            label2.Text = "Value";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(377, 7);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 3;
            label3.Text = "Script";
            // 
            // ParameterScript
            // 
            ParameterScript.AutoSize = true;
            ParameterScript.Location = new Point(377, 35);
            ParameterScript.Name = "ParameterScript";
            ParameterScript.Size = new Size(128, 20);
            ParameterScript.TabIndex = 4;
            ParameterScript.Text = "[Parameter Script]";
            // 
            // ScriptParameterValue
            // 
            ScriptParameterValue.Location = new Point(257, 32);
            ScriptParameterValue.Name = "ScriptParameterValue";
            ScriptParameterValue.Size = new Size(114, 28);
            ScriptParameterValue.TabIndex = 5;
            // 
            // ScriptContextParameterControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ScriptParameterValue);
            Controls.Add(ParameterScript);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ParameterName);
            Controls.Add(label1);
            Name = "ScriptContextParameterControl";
            Size = new Size(594, 74);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label ParameterName;
        private Label label2;
        private Label label3;
        private Label ParameterScript;
        private ScriptParameterValueControl ScriptParameterValue;
    }
}
