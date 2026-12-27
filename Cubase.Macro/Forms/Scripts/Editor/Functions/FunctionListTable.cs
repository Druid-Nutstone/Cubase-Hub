using Cubase.Macro.Models;

namespace Cubase.Macro.Forms.Scripts.Editor.Functions
{
    public class FunctionListTable : TableLayoutPanel
    {
        private readonly FunctionHelperControl functionHelperControl;
        private int _lastAppliedWidth = -1;

        private Action<ScriptFunctionModel> OnFunctionSelected;

        private Action<ScriptFunctionModel> OnPropertySelected;

        public FunctionListTable(FunctionHelperControl functionHelperControl, Action<ScriptFunctionModel> onFunctionSelected, Action<ScriptFunctionModel> onPropertySelected) : base()
        {
            this.functionHelperControl = functionHelperControl;
            this.OnFunctionSelected = onFunctionSelected;
            this.OnPropertySelected = onPropertySelected;
            Dock = DockStyle.Top;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ColumnCount = 1;
            GrowStyle = TableLayoutPanelGrowStyle.AddRows;

            ColumnStyles.Clear();
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            ParentChanged += (_, _) => HookParentResize();
            HandleCreated += (_, _) => SyncWidthToParent();
            HookParentResize();
        }

        private void HookParentResize()
        {
            if (Parent is null) return;

            if (Parent is Panel panel)
            {
                panel.AutoScroll = true;
                panel.HorizontalScroll.Enabled = false;
                panel.HorizontalScroll.Visible = false;
            }

            Parent.ClientSizeChanged -= OnParentClientSizeChanged;
            Parent.ClientSizeChanged += OnParentClientSizeChanged;
            SyncWidthToParent();
        }

        private void OnParentClientSizeChanged(object? sender, EventArgs e) => SyncWidthToParent();

        public void SyncWidthToParent()
        {
            if (Parent is null || Parent.ClientSize.Width <= 0) return;

            // ClientSize.Width already excludes the vertical scrollbar when AutoScroll is active.
            int targetWidth = Math.Max(80, Parent.ClientSize.Width - Margin.Horizontal);

            if (targetWidth == _lastAppliedWidth && Width == targetWidth)
                return;

            _lastAppliedWidth = targetWidth;

            SuspendLayout();
            try
            {
                // Clamp width without locking height or triggering overlapping row passes.
                MinimumSize = Size.Empty;
                MaximumSize = new Size(targetWidth, 0);
                Width = targetWidth;

                int childWidth = Math.Max(40, targetWidth - Padding.Horizontal);

                foreach (Control ctrl in Controls)
                {
                    ctrl.MaximumSize = new Size(Math.Max(40, childWidth - ctrl.Margin.Horizontal), 0);

                    if (ctrl is FunctionDetailControl detail)
                    {
                        detail.UpdateWrapWidth(Math.Max(40, childWidth - ctrl.Margin.Horizontal));
                    }
                }
            }
            finally
            {
                ResumeLayout(true);
                // Parent.Invalidate(true);
            }
        }

        public void Populate(ScriptFunctionModelCollection scriptFunctions, string? filter)
        {
            SuspendLayout();
            try
            {
                foreach (Control c in Controls)
                    c.Dispose();

                Controls.Clear();
                RowStyles.Clear();
                RowCount = 0;

                AddFunctions("Internal Functions", ScriptFunctionSource.Internal, scriptFunctions, filter);
                AddFunctions("Import Functions", ScriptFunctionSource.Imports, scriptFunctions, filter);
                AddFunctions("Midi Functions", ScriptFunctionSource.Midi, scriptFunctions, filter);
                AddFunctions("Local Functions", ScriptFunctionSource.Local, scriptFunctions, filter);

                _lastAppliedWidth = -1; // Force width/wrap sync after repopulating
                SyncWidthToParent();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void AddFunctions(
            string header,
            ScriptFunctionSource scriptFunctionSource,
            ScriptFunctionModelCollection scriptFunctions,
            string? filter)
        {
            AddHeader(header);

            foreach (var initFunc in scriptFunctions.GetBySourceType(scriptFunctionSource))
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    bool matchesName = initFunc.Name?.Contains(filter, StringComparison.OrdinalIgnoreCase) ?? false;
                    bool matchesDesc = initFunc.Description?.Contains(filter, StringComparison.OrdinalIgnoreCase) ?? false;

                    if (!matchesName && !matchesDesc)
                        continue;
                }

                AddFunction(initFunc);
            }
        }

        private void AddFunction(ScriptFunctionModel? scriptFunction)
        {
            if (scriptFunction is null) return;
            AddRowControl(new FunctionDetailControl(scriptFunction, this.OnFunctionSelected, this.OnPropertySelected));
        }

        private void AddHeader(string header)
        {
            var label = new Label()
            {
                BackColor = Color.FromArgb(52, 58, 70),
                ForeColor = Color.FromArgb(245, 247, 250),
                AutoSize = true,
                //Height = 30,
                //MinimumSize = new Size(0, 30),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font.FontFamily, Font.Size, FontStyle.Bold),
                Text = header
            };
            AddRowControl(label);
        }

        public void AddRowControl(Control cntrl)
        {
            int row = RowCount++;
            RowStyles.Add(new RowStyle(SizeType.AutoSize));

            cntrl.Margin = new Padding(3, 3, 3, 3);
            cntrl.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

            Controls.Add(cntrl, 0, row);
        }
    }
}
