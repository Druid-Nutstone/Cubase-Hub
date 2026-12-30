namespace Cubase.Macro.Forms.CubasePlugins.InsertPluginSet
{
    partial class InsertPluginSetControl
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
            PluginSetName = new Label();
            InsertTrack = new ComboBox();
            label1 = new Label();
            PluginContainer = new GroupBox();
            StartInsert = new Button();
            SuspendLayout();
            // 
            // PluginSetName
            // 
            PluginSetName.AutoSize = true;
            PluginSetName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PluginSetName.Location = new Point(31, 28);
            PluginSetName.Name = "PluginSetName";
            PluginSetName.Size = new Size(129, 20);
            PluginSetName.TabIndex = 0;
            PluginSetName.Text = "[PluginSetName]";
            // 
            // InsertTrack
            // 
            InsertTrack.FormattingEnabled = true;
            InsertTrack.Location = new Point(31, 82);
            InsertTrack.Name = "InsertTrack";
            InsertTrack.Size = new Size(452, 28);
            InsertTrack.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(31, 59);
            label1.Name = "label1";
            label1.Size = new Size(124, 20);
            label1.TabIndex = 2;
            label1.Text = "Insert Into Track";
            // 
            // PluginContainer
            // 
            PluginContainer.Location = new Point(30, 135);
            PluginContainer.Name = "PluginContainer";
            PluginContainer.Padding = new Padding(10);
            PluginContainer.Size = new Size(453, 185);
            PluginContainer.TabIndex = 5;
            PluginContainer.TabStop = false;
            PluginContainer.Text = "Plugins";
            // 
            // StartInsert
            // 
            StartInsert.Location = new Point(489, 147);
            StartInsert.Name = "StartInsert";
            StartInsert.Size = new Size(94, 29);
            StartInsert.TabIndex = 6;
            StartInsert.Text = "Start Insert";
            StartInsert.UseVisualStyleBackColor = true;
            // 
            // InsertPluginSetControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(StartInsert);
            Controls.Add(PluginContainer);
            Controls.Add(label1);
            Controls.Add(InsertTrack);
            Controls.Add(PluginSetName);
            Name = "InsertPluginSetControl";
            Size = new Size(615, 357);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label PluginSetName;
        private ComboBox InsertTrack;
        private Label label1;
        private GroupBox PluginContainer;
        private Button StartInsert;
    }
}
