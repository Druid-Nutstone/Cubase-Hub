namespace Cubase.Macro.Forms.Scripts
{
    partial class EditScriptForm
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
            MainMenu = new MenuStrip();
            MainPanel = new Panel();
            splitter1 = new Splitter();
            FunctionPanel = new Panel();
            SuspendLayout();
            // 
            // MainMenu
            // 
            MainMenu.ImageScalingSize = new Size(20, 20);
            MainMenu.Location = new Point(0, 0);
            MainMenu.Name = "MainMenu";
            MainMenu.Size = new Size(1031, 24);
            MainMenu.TabIndex = 0;
            // 
            // MainPanel
            // 
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 24);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(1031, 547);
            MainPanel.TabIndex = 1;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Right;
            splitter1.Location = new Point(1027, 24);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 547);
            splitter1.TabIndex = 2;
            splitter1.TabStop = false;
            // 
            // FunctionPanel
            // 
            FunctionPanel.Dock = DockStyle.Right;
            FunctionPanel.Location = new Point(830, 24);
            FunctionPanel.Name = "FunctionPanel";
            FunctionPanel.Size = new Size(197, 547);
            FunctionPanel.TabIndex = 3;
            // 
            // EditScriptForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 571);
            Controls.Add(FunctionPanel);
            Controls.Add(splitter1);
            Controls.Add(MainPanel);
            Controls.Add(MainMenu);
            MainMenuStrip = MainMenu;
            Name = "EditScriptForm";
            Text = "NewScriptForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MainMenu;
        private Panel MainPanel;
        private Splitter splitter1;
        private Panel FunctionPanel;
    }
}