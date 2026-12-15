namespace Cubase.Macro.Forms.Scripts.Editor
{
    partial class ScriptEditorControl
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
            SyntaxCheck = new CheckBox();
            NewScript = new Button();
            RunScript = new Button();
            ScriptResultPanel = new Panel();
            ScriptResult = new ScriptResultControl();
            splitter1 = new Splitter();
            MainPanel = new Panel();
            panel1.SuspendLayout();
            ScriptResultPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(SyntaxCheck);
            panel1.Controls.Add(NewScript);
            panel1.Controls.Add(RunScript);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1030, 42);
            panel1.TabIndex = 0;
            // 
            // SyntaxCheck
            // 
            SyntaxCheck.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SyntaxCheck.AutoSize = true;
            SyntaxCheck.Location = new Point(900, 10);
            SyntaxCheck.Name = "SyntaxCheck";
            SyntaxCheck.Size = new Size(117, 24);
            SyntaxCheck.TabIndex = 2;
            SyntaxCheck.Text = "Syntax Check";
            SyntaxCheck.UseVisualStyleBackColor = true;
            // 
            // NewScript
            // 
            NewScript.Location = new Point(132, 7);
            NewScript.Name = "NewScript";
            NewScript.Size = new Size(109, 29);
            NewScript.TabIndex = 1;
            NewScript.Text = "＋New Script ";
            NewScript.UseVisualStyleBackColor = true;
            // 
            // RunScript
            // 
            RunScript.Location = new Point(17, 7);
            RunScript.Name = "RunScript";
            RunScript.Size = new Size(94, 29);
            RunScript.TabIndex = 0;
            RunScript.Text = "▶ Run";
            RunScript.UseVisualStyleBackColor = true;
            // 
            // ScriptResultPanel
            // 
            ScriptResultPanel.Controls.Add(ScriptResult);
            ScriptResultPanel.Dock = DockStyle.Bottom;
            ScriptResultPanel.Location = new Point(0, 237);
            ScriptResultPanel.Name = "ScriptResultPanel";
            ScriptResultPanel.Size = new Size(1030, 223);
            ScriptResultPanel.TabIndex = 1;
            // 
            // ScriptResult
            // 
            ScriptResult.Dock = DockStyle.Fill;
            ScriptResult.Location = new Point(0, 0);
            ScriptResult.Name = "ScriptResult";
            ScriptResult.Size = new Size(1030, 223);
            ScriptResult.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Bottom;
            splitter1.Location = new Point(0, 234);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(1030, 3);
            splitter1.TabIndex = 2;
            splitter1.TabStop = false;
            // 
            // MainPanel
            // 
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 42);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(1030, 192);
            MainPanel.TabIndex = 3;
            // 
            // ScriptEditorControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Controls.Add(splitter1);
            Controls.Add(ScriptResultPanel);
            Controls.Add(panel1);
            Name = "ScriptEditorControl";
            Size = new Size(1030, 460);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ScriptResultPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel ScriptResultPanel;
        private Button RunScript;
        private Button NewScript;
        private Splitter splitter1;
        private Panel MainPanel;
        private ScriptResultControl ScriptResult;
        private CheckBox SyntaxCheck;
    }
}
