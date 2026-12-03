using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Forms.ScriptContext
{
    public partial class ScriptContextParameterControl : UserControl
    {
        public ScriptContextParameterControl(ScriptMetaDataParameter? parameter,
                                             ScriptInfo? scriptInfo,
                                             Action<ScriptInfo> scriptInfoAction)
        {
            InitializeComponent();
            this.ParameterName.Text = parameter?.Name;
            this.ParameterScript.Text = scriptInfo?.Name;
            this.ScriptParameterValue.Initialise(parameter, scriptInfo, scriptInfoAction);
        }
    }
}
