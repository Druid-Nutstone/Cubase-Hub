using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    public class FunctionListViewDoNotUse : ListView
    {
        private readonly Dictionary<ScriptFunctionSource, ListViewGroup> groups = new();

        private readonly FunctionHelperControl functionHelperControl;

        public FunctionListViewDoNotUse(FunctionHelperControl functionHelperControl) : base()
        {
            this.functionHelperControl = functionHelperControl;
            this.View = View.Details;
            this.MultiSelect = false;
            this.FullRowSelect = true;
            this.ShowGroups = true;
            this.GridLines = false;
            this.Dock = DockStyle.Fill;
            // Explicit dark-mode baseline for items/subitems
            BackColor = Color.FromArgb(30, 30, 30);
            ForeColor = Color.FromArgb(230, 230, 230);
            this.UseCompatibleStateImageBehavior = false;
            this.Columns.Add("Function", 200);
            this.Columns.Add("Description", 360);
            this.InitializeGroups();
        }


        private void InitializeGroups()
        {
            foreach (ScriptFunctionSource source in Enum.GetValues<ScriptFunctionSource>())
            {
                var group = new ListViewGroup(source.ToString(), HorizontalAlignment.Left)
                {

                };
                groups[source] = group;
                this.Groups.Add(group);
            }
        }

        public void Populate(ScriptFunctionModelCollection scriptFunctions, string? filter)
        {
            this.Items.Clear();

            foreach (var func in scriptFunctions)
            {
                this.Items.Add(new FunctionListViewItem(func, this.groups));
            }
        }
    }


    public class FunctionListViewItem : ListViewItem
    {
        private ScriptFunctionModel FunctionModel { get; set; }

        public FunctionListViewItem(ScriptFunctionModel scriptFunctionModel, Dictionary<ScriptFunctionSource, ListViewGroup> groups)
        {
            this.FunctionModel = scriptFunctionModel;
            this.Text = scriptFunctionModel.Name;
            this.SubItems.Add(scriptFunctionModel.Description);
            this.Group = groups.TryGetValue(scriptFunctionModel.Source, out var grp) ? grp : groups[ScriptFunctionSource.Unknown];
            this.UseItemStyleForSubItems = true;
        }
    }
}
