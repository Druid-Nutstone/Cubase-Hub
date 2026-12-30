namespace Cubase.Macro.Forms.CubasePlugins.NewPluginSet
{
    partial class NewPluginSetControl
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
            PluginSetName = new TextBox();
            label2 = new Label();
            PluginSetTrack = new ComboBox();
            CreateButtonSet = new Button();
            StatusLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(30, 27);
            label1.Name = "label1";
            label1.Size = new Size(244, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter the name for this plugin set";
            // 
            // PluginSetName
            // 
            PluginSetName.Location = new Point(35, 48);
            PluginSetName.Name = "PluginSetName";
            PluginSetName.Size = new Size(435, 27);
            PluginSetName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(35, 106);
            label2.Name = "label2";
            label2.Size = new Size(296, 20);
            label2.TabIndex = 2;
            label2.Text = "Select the Track that contains the plugins";
            // 
            // PluginSetTrack
            // 
            PluginSetTrack.FormattingEnabled = true;
            PluginSetTrack.Location = new Point(37, 130);
            PluginSetTrack.Name = "PluginSetTrack";
            PluginSetTrack.Size = new Size(294, 28);
            PluginSetTrack.TabIndex = 3;
            // 
            // CreateButtonSet
            // 
            CreateButtonSet.Location = new Point(38, 192);
            CreateButtonSet.Name = "CreateButtonSet";
            CreateButtonSet.Size = new Size(94, 29);
            CreateButtonSet.TabIndex = 5;
            CreateButtonSet.Text = "Create";
            CreateButtonSet.UseVisualStyleBackColor = true;
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(38, 245);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(53, 20);
            StatusLabel.TabIndex = 6;
            StatusLabel.Text = "Ready;";
            // 
            // NewPluginSetControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(StatusLabel);
            Controls.Add(CreateButtonSet);
            Controls.Add(PluginSetTrack);
            Controls.Add(label2);
            Controls.Add(PluginSetName);
            Controls.Add(label1);
            Name = "NewPluginSetControl";
            Size = new Size(540, 313);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox PluginSetName;
        private Label label2;
        private ComboBox PluginSetTrack;
        private Button CreateButtonSet;
        private Label StatusLabel;
    }
}
