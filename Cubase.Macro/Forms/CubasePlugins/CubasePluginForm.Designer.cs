namespace Cubase.Macro.Forms.CubasePlugins
{
    partial class CubasePluginForm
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
            TopPanel = new Panel();
            NewPluginSet = new Button();
            ControlPanel = new Panel();
            ViewPluginSets = new Button();
            TopPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.Controls.Add(ViewPluginSets);
            TopPanel.Controls.Add(NewPluginSet);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(779, 58);
            TopPanel.TabIndex = 0;
            // 
            // NewPluginSet
            // 
            NewPluginSet.Location = new Point(12, 15);
            NewPluginSet.Name = "NewPluginSet";
            NewPluginSet.Size = new Size(131, 29);
            NewPluginSet.TabIndex = 0;
            NewPluginSet.Text = "New Plugin Set";
            NewPluginSet.UseVisualStyleBackColor = true;
            // 
            // ControlPanel
            // 
            ControlPanel.Dock = DockStyle.Fill;
            ControlPanel.Location = new Point(0, 58);
            ControlPanel.Name = "ControlPanel";
            ControlPanel.Size = new Size(779, 364);
            ControlPanel.TabIndex = 1;
            // 
            // ViewPluginSets
            // 
            ViewPluginSets.Location = new Point(158, 15);
            ViewPluginSets.Name = "ViewPluginSets";
            ViewPluginSets.Size = new Size(131, 29);
            ViewPluginSets.TabIndex = 1;
            ViewPluginSets.Text = "View Plugins";
            ViewPluginSets.UseVisualStyleBackColor = true;
            // 
            // CubasePluginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(779, 422);
            Controls.Add(ControlPanel);
            Controls.Add(TopPanel);
            Name = "CubasePluginForm";
            Text = "CubasePluginForm";
            TopPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Button NewPluginSet;
        private Panel ControlPanel;
        private Button ViewPluginSets;
    }
}