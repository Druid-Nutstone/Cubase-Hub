namespace Cubase.Macro.Forms.Scripts.Editor
{
    partial class FunctionHelperControl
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
            HeaderPanel = new Panel();
            SearchText = new TextBox();
            label1 = new Label();
            PropertyPanel = new Panel();
            splitter1 = new Splitter();
            FunctionPanel = new Panel();
            ClearSearch = new Button();
            HeaderPanel.SuspendLayout();
            SuspendLayout();
            // 
            // HeaderPanel
            // 
            HeaderPanel.Controls.Add(ClearSearch);
            HeaderPanel.Controls.Add(SearchText);
            HeaderPanel.Controls.Add(label1);
            HeaderPanel.Dock = DockStyle.Top;
            HeaderPanel.Location = new Point(0, 0);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new Size(173, 63);
            HeaderPanel.TabIndex = 0;
            // 
            // SearchText
            // 
            SearchText.Location = new Point(11, 26);
            SearchText.Name = "SearchText";
            SearchText.Size = new Size(125, 27);
            SearchText.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(9, 6);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Search";
            // 
            // PropertyPanel
            // 
            PropertyPanel.Dock = DockStyle.Bottom;
            PropertyPanel.Location = new Point(0, 309);
            PropertyPanel.Name = "PropertyPanel";
            PropertyPanel.Size = new Size(173, 147);
            PropertyPanel.TabIndex = 1;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Bottom;
            splitter1.Location = new Point(0, 305);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(173, 4);
            splitter1.TabIndex = 2;
            splitter1.TabStop = false;
            // 
            // FunctionPanel
            // 
            FunctionPanel.AutoScroll = true;
            FunctionPanel.Dock = DockStyle.Fill;
            FunctionPanel.Location = new Point(0, 63);
            FunctionPanel.Name = "FunctionPanel";
            FunctionPanel.Size = new Size(173, 242);
            FunctionPanel.TabIndex = 3;
            // 
            // ClearSearch
            // 
            ClearSearch.Location = new Point(142, 25);
            ClearSearch.Name = "ClearSearch";
            ClearSearch.Size = new Size(26, 29);
            ClearSearch.TabIndex = 2;
            ClearSearch.Text = "X";
            ClearSearch.UseVisualStyleBackColor = true;
            // 
            // FunctionHelperControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(FunctionPanel);
            Controls.Add(splitter1);
            Controls.Add(PropertyPanel);
            Controls.Add(HeaderPanel);
            Name = "FunctionHelperControl";
            Size = new Size(173, 456);
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel HeaderPanel;
        private Panel PropertyPanel;
        private Splitter splitter1;
        private Panel FunctionPanel;
        private TextBox SearchText;
        private Label label1;
        private Button ClearSearch;
    }
}
