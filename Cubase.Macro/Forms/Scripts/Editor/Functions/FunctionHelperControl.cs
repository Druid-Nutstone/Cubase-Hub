using Cubase.Macro.Forms.Scripts.Editor.Functions;
using Cubase.Macro.Models;
using Cubase.Macro.Services.Scripts;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Scripts.MainService;
using Microsoft.Extensions.DependencyInjection;

namespace Cubase.Macro.Forms.Scripts.Editor
{
    public partial class FunctionHelperControl : UserControl
    {
        private readonly IServiceProvider serviceProvider;

        private readonly ScriptEditorControl scriptEditorControl;

        private IScriptLoader scriptLoader;

        private IScriptService scriptService;

        private FunctionListTable functionListView;

        private string sourceScriptText;

        private List<string> imports = new();

        private string? filter;

        Action<ScriptFunctionModel> OnFunctionSelected;

        private ScriptFunctionModelCollection functions = new ScriptFunctionModelCollection();

        public FunctionHelperControl(IServiceProvider serviceProvider, ScriptEditorControl scriptEditorControl, Action<ScriptFunctionModel> onFunctionSelected)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.scriptEditorControl = scriptEditorControl;
            this.scriptLoader = this.serviceProvider.GetService<IScriptLoader>();
            this.scriptService = this.serviceProvider.GetService<IScriptService>();
            this.OnFunctionSelected = onFunctionSelected;
            this.Dock = DockStyle.Fill;
            this.FunctionPanel.Controls.Clear();
            this.functionListView = new FunctionListTable(this, this.OnFunctionSelected, this.OnPropertySelected);
            this.FunctionPanel.Controls.Add(this.functionListView);
            this.SearchText.TextChanged += SearchText_TextChanged;
            this.ClearSearch.Click += ClearSearch_Click;
        }

        private void OnPropertySelected(ScriptFunctionModel scriptFunctionModel)
        {
            this.FunctionProperties.SelectedObject = scriptFunctionModel;
        }

        private void ClearSearch_Click(object? sender, EventArgs e)
        {
            this.filter = string.Empty;
            this.FunctionPanel.ScrollControlIntoView(this.functionListView.Controls[0]);
            this.functionListView.Populate(this.functions, filter);
        }

        private void SearchText_TextChanged(object? sender, EventArgs e)
        {
            filter = this.SearchText.Text;
            if (filter.Length > 2)
            {
                this.functionListView.Populate(this.functions, filter);
            }
        }

        private void InitialiseInternalMidiAndFunctions()
        {
            foreach (var internalFunction in this.scriptService.GetScriptCommands())
            {
                this.functions.Add(new ScriptFunctionModel()
                {
                    Name = internalFunction.Name,
                    Description = internalFunction.Description,
                    Source = ScriptFunctionSource.Internal
                });
            }
            foreach (var midiFunction in this.scriptService.GetMidiCommands())
            {
                this.functions.Add(new ScriptFunctionModel()
                {
                    Name = midiFunction.Name,
                    Description = $"{midiFunction.Key}{midiFunction.Note}",
                    Source = ScriptFunctionSource.Midi
                });
            }
        }

        public void LoadFunctions(string scriptText)
        {
            this.sourceScriptText = scriptText;
            this.LoadControls(scriptText);
            this.scriptEditorControl.SetFunctions(this.functions);
            this.functionListView.Populate(this.functions, filter);
        }


        private void LoadControls(string scriptText)
        {
            this.functions = new ScriptFunctionModelCollection();
            this.imports = new();
            this.InitialiseInternalMidiAndFunctions();
            var metaData = this.GetMetaData(scriptText);
            if (metaData != null)
            {
                GetLocalFunctions(metaData, ScriptFunctionSource.Local);
                ProcessScriptMetaDataImports(metaData);
            }
        }

        private MacroScriptMetaData? GetMetaData(string scriptText)
        {
            return this.scriptService.GetScriptFromText(scriptText, (err) =>
            {
                MessageBox.Show($"Could not load script {err}");
            });
        }

        private void LoadImportFunctions(string import)
        {
            var importScriptText = this.scriptLoader.GetImportScript(import);
            if (importScriptText == null)
            {
                MessageBox.Show($"The import script {import}. Does Not Exist");
                return;
            }
            var metaData = this.GetMetaData(importScriptText);
            GetLocalFunctions(metaData, ScriptFunctionSource.Imports);
        }

        private void ProcessScriptMetaDataImports(MacroScriptMetaData? scriptMetaData)
        {
            if (scriptMetaData != null)
            {
                if (this.imports.Count == 0)
                {
                    this.imports = scriptMetaData.Imports
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    foreach (var newImport in this.imports)
                    {
                        this.LoadImportFunctions(newImport);
                    }
                }
                else
                {
                    var existing = new HashSet<string>(this.imports, StringComparer.OrdinalIgnoreCase);

                    var newImports = scriptMetaData.Imports
                        .Where(imp => !existing.Contains(imp))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    foreach (var newImport in newImports)
                    {
                        this.LoadImportFunctions(newImport);
                    }

                    // Use newImports to load/resolve only newly added scripts, then:
                    this.imports.AddRange(newImports);
                }
            }

        }

        private void GetLocalFunctions(MacroScriptMetaData? metaData, ScriptFunctionSource scriptFunctionSource)
        {
            if (metaData != null)
            {
                var scriptFunctions = metaData?.Statements.OfType<FunctionDeclaration>()
                      .ToList();
                foreach (var func in scriptFunctions)
                {

                    this.functions.Add(new ScriptFunctionModel()
                    {
                        Name = func.Name,
                        Description = func.Help?.Summary,
                        Returns = func.Help?.Returns,
                        Source = scriptFunctionSource,
                        Parameters = GetScriptParameters(func.Parameters, func?.Help?.Parameters)

                    });
                }
            }
        }

        private List<ScriptParameter> GetScriptParameters(List<string> scriptParameters, Dictionary<string, string>? helpParameters)
        {
            var paramList = new List<ScriptParameter>();
            foreach (var p in scriptParameters)
            {
                var value = helpParameters != null
                            ? (helpParameters.ContainsKey(p) ? helpParameters[p] : "unknown")
                            : "unknown";
                paramList.Add(new ScriptParameter() { Name = p, Value = value });
            }
            return paramList;
        }

    }
}
