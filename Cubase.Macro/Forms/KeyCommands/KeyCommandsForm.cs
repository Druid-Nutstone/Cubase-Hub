using Cubase.Macro.Common.Models;
using HtmlAgilityPack;
using System.Text;

namespace Cubase.Macro.Forms.KeyCommands
{
    public partial class KeyCommandsForm : Form
    {
        private MidiKeyCommandCollection midiKeyCollection;

        private MidiKeyListView keys;

        public KeyCommandsForm()
        {
            Application.SetColorMode(SystemColorMode.Dark);
            InitializeComponent();
            this.Text = "Midi Key Commands";
            this.FilterText.TextChanged += FilterText_TextChanged;
            this.ClearButton.Click += ClearButton_Click;
            this.StartPosition = FormStartPosition.CenterParent;
            GetKeyCommands();
            this.keys = new MidiKeyListView();
            this.keys.PopulateKeys(this.midiKeyCollection);
            this.MainPanel.Controls.Add(this.keys);
            var categories = this.midiKeyCollection.Select(x => x.Category).Distinct();
            this.Categories.Items.AddRange(categories.ToArray());
            this.Categories.SelectedIndexChanged += Categories_SelectedIndexChanged;
            this.Categories.Items.Add("ALL");
        }

        private void Categories_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (Categories.SelectedItem.ToString() == "ALL")
            {
                this.ClearButton_Click(null, new EventArgs());
                return;
            }
            this.keys.PopulateKeys(this.midiKeyCollection.FilterByCategory(this.Categories.SelectedItem.ToString()));
        }

        private void ClearButton_Click(object? sender, EventArgs e)
        {
            this.FilterText.Text = string.Empty;
            this.keys.PopulateKeys(this.midiKeyCollection);
        }

        private void FilterText_TextChanged(object? sender, EventArgs e)
        {
            if (this.FilterText.Text.Length >= 3)
            {
                this.keys.PopulateKeys(this.midiKeyCollection.Filter(this.FilterText.Text));
            }
        }

        private void GetKeyCommands()
        {
            var doc = new HtmlAgilityPack.HtmlDocument
            {
                OptionFixNestedTags = true,
                OptionAutoCloseOnEnd = true
            };
            doc.Load(CubaseMacroConstants.KeyCommandsHtmlLocation, Encoding.UTF8);

            // Select all command nodes (excludes category nodes)
            var nodes = doc.DocumentNode.SelectNodes("//li[contains(concat(' ', normalize-space(@class), ' '), ' tblcmd_node_name ')]");

            if (nodes is null || nodes.Count == 0)
            {
                return;
            }

            this.midiKeyCollection = new MidiKeyCommandCollection();

            foreach (var li in nodes)
            {
                string id = HtmlEntity.DeEntitize(li.GetAttributeValue("id", "")).Trim();
                string snippetBase = HtmlEntity.DeEntitize(li.GetAttributeValue("snippet", "")).Trim();

                // Command label is the direct text inside <li> (after the <svg> icon), excluding nested <ul> if any
                string description = GetDirectInnerText(li);
                var snippetEntries = snippetBase.Split(',', StringSplitOptions.RemoveEmptyEntries);
                var snippetCategory = snippetEntries[0].Replace("'", "").Trim();
                var snippetCommand = snippetEntries[1].Replace("'", "").Trim();

                this.midiKeyCollection.Add(new MidiKey()
                {
                    Category = snippetCategory,
                    Command = snippetCommand,
                    Description = description
                });
            }
        }

        private string GetDirectInnerText(HtmlNode element)
        {
            var sb = new StringBuilder();
            foreach (var child in element.ChildNodes)
            {
                if (child.NodeType == HtmlNodeType.Text)
                {
                    sb.Append(HtmlEntity.DeEntitize(child.InnerText));
                }
            }
            return sb.ToString().Trim();
        }
    }
}
