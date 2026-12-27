namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    partial class FunctionHeaderGroupControl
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
            HeaderLabel = new Label();
            SuspendLayout();
            // 
            // HeaderLabel
            // 
            HeaderLabel.Location = new Point(3, 5);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new Size(68, 20);
            HeaderLabel.TabIndex = 0;
            HeaderLabel.Text = "[Header]";
            // 
            // FunctionHeaderGroupControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(HeaderLabel);
            Name = "FunctionHeaderGroupControl";
            Size = new Size(150, 31);
            ResumeLayout(false);
        }

        #endregion

        private Label HeaderLabel;
    }
}
