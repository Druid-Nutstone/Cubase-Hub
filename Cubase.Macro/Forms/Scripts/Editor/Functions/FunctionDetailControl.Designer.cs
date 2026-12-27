namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    partial class FunctionDetailControl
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
            FunctionName = new Label();
            FunctionDescription = new Label();
            SuspendLayout();
            // 
            // FunctionName
            // 
            FunctionName.AutoSize = true;
            FunctionName.Location = new Point(12, 0);
            FunctionName.Name = "FunctionName";
            FunctionName.Size = new Size(50, 20);
            FunctionName.TabIndex = 0;
            FunctionName.Text = "label1";
            // 
            // FunctionDescription
            // 
            FunctionDescription.AutoSize = true;
            FunctionDescription.Location = new Point(12, 25);
            FunctionDescription.Name = "FunctionDescription";
            FunctionDescription.Size = new Size(50, 20);
            FunctionDescription.TabIndex = 1;
            FunctionDescription.Text = "label1";
            // 
            // FunctionDetailControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(FunctionDescription);
            Controls.Add(FunctionName);
            Name = "FunctionDetailControl";
            Size = new Size(206, 50);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label FunctionName;
        private Label FunctionDescription;
    }
}
