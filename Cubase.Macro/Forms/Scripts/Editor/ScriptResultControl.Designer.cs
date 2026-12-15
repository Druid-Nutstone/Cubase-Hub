namespace Cubase.Macro.Forms.Scripts.Editor
{
    partial class ScriptResultControl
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
            SelectedLogType = new ComboBox();
            label1 = new Label();
            MessagePanel = new Panel();
            MessageLabel = new Label();
            LogPanel = new Panel();
            panel1.SuspendLayout();
            MessagePanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(SelectedLogType);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(577, 43);
            panel1.TabIndex = 0;
            // 
            // SelectedLogType
            // 
            SelectedLogType.FormattingEnabled = true;
            SelectedLogType.Location = new Point(96, 7);
            SelectedLogType.Name = "SelectedLogType";
            SelectedLogType.Size = new Size(189, 28);
            SelectedLogType.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 11);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Log Type:";
            // 
            // MessagePanel
            // 
            MessagePanel.Controls.Add(MessageLabel);
            MessagePanel.Dock = DockStyle.Bottom;
            MessagePanel.Location = new Point(0, 227);
            MessagePanel.Name = "MessagePanel";
            MessagePanel.Size = new Size(577, 36);
            MessagePanel.TabIndex = 1;
            // 
            // MessageLabel
            // 
            MessageLabel.AutoSize = true;
            MessageLabel.Location = new Point(5, 8);
            MessageLabel.Name = "MessageLabel";
            MessageLabel.Size = new Size(53, 20);
            MessageLabel.TabIndex = 0;
            MessageLabel.Text = "Ready;";
            // 
            // LogPanel
            // 
            LogPanel.Dock = DockStyle.Fill;
            LogPanel.Location = new Point(0, 43);
            LogPanel.Name = "LogPanel";
            LogPanel.Size = new Size(577, 184);
            LogPanel.TabIndex = 2;
            // 
            // ScriptResultControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(LogPanel);
            Controls.Add(MessagePanel);
            Controls.Add(panel1);
            Name = "ScriptResultControl";
            Size = new Size(577, 263);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            MessagePanel.ResumeLayout(false);
            MessagePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel MessagePanel;
        private Panel LogPanel;
        private Label MessageLabel;
        private ComboBox SelectedLogType;
        private Label label1;
    }
}
