using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Main.Buttons;
using Cubase.Macro.Forms.ScriptContext;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Scripts.Parameters;

namespace Cubase.Macro.Services.MacroContext
{
    public class MacroContextService : IMacroContextService
    {

        private readonly IScriptParameterService scriptParameterService;

        private readonly IScriptLoader scriptLoader;

        private readonly IServiceProvider serviceProvider;

        public MacroContextService(IScriptParameterService scriptParameterService,
                                   IScriptLoader scriptLoader,
                                   IServiceProvider serviceProvider)
        {
            this.scriptParameterService = scriptParameterService;
            this.scriptLoader = scriptLoader;
            this.serviceProvider = serviceProvider;
        }

        public void ShowContextMenu(CubaseMacro macro, MacroButton macroButton)
        {
            switch (macro.MacroType)
            {
                case CubaseMacroType.KeyCommand:
                    ShowKeyCommandContextMenu(macro, macroButton);
                    break;
                case CubaseMacroType.Menu:
                default: // no context menu for menu's ? - yet !
                    break;
            }
        }

        private void ShowKeyCommandContextMenu(CubaseMacro macro, MacroButton macroButton)
        {
            // can only show context menu if the macro is NOT toggled
            if (macro.ToggleState == CubaseMacroToggleState.Off || macro.ToggleState == CubaseMacroToggleState.NotApplicable)
            {
                var scripts = macro.ToggleOffKeys
                    .Where(x => x.Category == CubaseMacroConstants.Script).ToList();
                scripts.AddRange(macro.ToggleOnKeys.Where(x => x.Category == CubaseMacroConstants.Script));
                if (scripts.Count > 0)
                {
                    ShowScriptContextMenu(scripts, macro, macroButton);
                }
            }
        }

        private void ShowScriptContextMenu(List<CubaseKeyCommand> scripts, CubaseMacro macro, MacroButton macroButton)
        {
            var scriptContextForm = new ScriptContextForm(serviceProvider, macroButton, scripts);
            scriptContextForm.ShowDialog();
        }
    }
}
