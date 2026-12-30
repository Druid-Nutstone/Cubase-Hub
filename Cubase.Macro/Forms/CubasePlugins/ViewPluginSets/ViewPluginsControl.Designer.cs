namespace Cubase.Macro.Forms.CubasePlugins.ViewPluginSets
{
    partial class ViewPluginsControl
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
            TopPanel = new Panel();
            ClearFilter = new Button();
            FilterPlugins = new ComboBox();
            label1 = new Label();
            MainPanel = new Panel();
            label2 = new Label();
            TopPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.Controls.Add(label2);
            TopPanel.Controls.Add(ClearFilter);
            TopPanel.Controls.Add(FilterPlugins);
            TopPanel.Controls.Add(label1);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(511, 47);
            TopPanel.TabIndex = 0;
            // 
            // ClearFilter
            // 
            ClearFilter.Location = new Point(272, 9);
            ClearFilter.Name = "ClearFilter";
            ClearFilter.Size = new Size(33, 29);
            ClearFilter.TabIndex = 2;
            ClearFilter.Text = "X";
            ClearFilter.UseVisualStyleBackColor = true;
            // 
            // FilterPlugins
            // 
            FilterPlugins.FormattingEnabled = true;
            FilterPlugins.Location = new Point(122, 9);
            FilterPlugins.Name = "FilterPlugins";
            FilterPlugins.Size = new Size(151, 28);
            FilterPlugins.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(16, 13);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 0;
            label1.Text = "Filter Plugins";
            // 
            // MainPanel
            // 
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 47);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(511, 235);
            MainPanel.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = Color.Orange;
            label2.Location = new Point(331, 13);
            label2.Name = "label2";
            label2.Size = new Size(160, 20);
            label2.TabIndex = 3;
            label2.Text = "Right Click For Options";
            // 
            // ViewPluginsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(MainPanel);
            Controls.Add(TopPanel);
            Name = "ViewPluginsControl";
            Size = new Size(511, 282);
            TopPanel.ResumeLayout(false);
            TopPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Panel MainPanel;
        private ComboBox FilterPlugins;
        private Label label1;
        private Button ClearFilter;
        private Label label2;
    }
}
