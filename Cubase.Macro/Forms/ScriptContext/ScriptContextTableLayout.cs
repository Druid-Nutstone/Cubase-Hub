using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Scripts.Parameters;

namespace Cubase.Macro.Forms.ScriptContext
{
    public class ScriptContextTableLayout : TableLayoutPanel
    {
        private readonly Action<ScriptInfo> scriptInfoAction;
        private readonly IScriptParameterService scriptParameterService;

        public ScriptContextTableLayout(Action<ScriptInfo> scriptInfoAction, IScriptParameterService scriptParameterService) : base()
        {
            this.scriptInfoAction = scriptInfoAction;
            this.scriptParameterService = scriptParameterService;
            Dock = DockStyle.Top;

            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            ColumnCount = 1;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            GrowStyle = TableLayoutPanelGrowStyle.AddRows;

            AutoScroll = false;
        }

        public void AddScript(ScriptInfo scriptInfo)
        {
            if (scriptInfo != null)
            {
                foreach (var parameter in scriptInfo.Parameters)
                {
                    var existingParameter = this.scriptParameterService.GetParameter(parameter.Name);
                    if (existingParameter != null)
                    {
                        parameter.Value = existingParameter.Value;
                    }
                    var parameterControl = new ScriptContextParameterControl(parameter, scriptInfo, this.scriptInfoAction);
                    this.Controls.Add(parameterControl, 0, this.RowCount);
                    this.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    this.RowCount++;
                }
            }

        }
    }
}
