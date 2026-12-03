namespace Cubase.Macro.Forms.ScriptContext
{
    partial class ScriptContextControl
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
            panel1 = new Panel();
            MacroName = new Label();
            CloseButton = new Button();
            ParameterContentPanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(MacroName);
            panel1.Controls.Add(CloseButton);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(518, 38);
            panel1.TabIndex = 0;
            // 
            // MacroName
            // 
            MacroName.AutoSize = true;
            MacroName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            MacroName.Location = new Point(16, 9);
            MacroName.Name = "MacroName";
            MacroName.Size = new Size(111, 20);
            MacroName.TabIndex = 1;
            MacroName.Text = "[Macro Name]";
            // 
            // CloseButton
            // 
            CloseButton.Location = new Point(472, 4);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(30, 30);
            CloseButton.TabIndex = 0;
            CloseButton.Text = "🗙";
            CloseButton.UseVisualStyleBackColor = true;
            // 
            // ParameterContentPanel
            // 
            ParameterContentPanel.AutoScroll = true;
            ParameterContentPanel.Dock = DockStyle.Fill;
            ParameterContentPanel.Location = new Point(0, 38);
            ParameterContentPanel.Name = "ParameterContentPanel";
            ParameterContentPanel.Size = new Size(518, 192);
            ParameterContentPanel.TabIndex = 1;
            // 
            // ScriptContextControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ParameterContentPanel);
            Controls.Add(panel1);
            Name = "ScriptContextControl";
            Size = new Size(518, 230);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button CloseButton;
        private Panel ParameterContentPanel;
        private Label MacroName;
    }
}
