namespace Cubase.Macro.Forms.KeyCommands
{
    partial class KeyCommandsForm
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
            panel1 = new Panel();
            label2 = new Label();
            ClearButton = new Button();
            FilterText = new TextBox();
            label1 = new Label();
            MainPanel = new Panel();
            Categories = new ComboBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(Categories);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ClearButton);
            panel1.Controls.Add(FilterText);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(977, 72);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(667, 9);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 3;
            label2.Text = "Category";
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(400, 31);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(27, 29);
            ClearButton.TabIndex = 2;
            ClearButton.Text = "X";
            ClearButton.UseVisualStyleBackColor = true;
            // 
            // FilterText
            // 
            FilterText.Location = new Point(23, 32);
            FilterText.Name = "FilterText";
            FilterText.Size = new Size(391, 27);
            FilterText.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(23, 9);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Filter";
            // 
            // MainPanel
            // 
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 72);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(977, 378);
            MainPanel.TabIndex = 1;
            // 
            // Categories
            // 
            Categories.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Categories.FormattingEnabled = true;
            Categories.Location = new Point(667, 31);
            Categories.Name = "Categories";
            Categories.Size = new Size(282, 28);
            Categories.TabIndex = 4;
            // 
            // KeyCommandsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 450);
            Controls.Add(MainPanel);
            Controls.Add(panel1);
            Name = "KeyCommandsForm";
            Text = "KeyCommandsForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel MainPanel;
        private Button ClearButton;
        private TextBox FilterText;
        private Label label1;
        private Label label2;
        private ComboBox Categories;
    }
}