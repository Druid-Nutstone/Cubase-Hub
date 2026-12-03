using Cubase.Macro.Common.Models;
using Cubase.Macro.Forms.Main.Buttons;

namespace Cubase.Macro.Services.MacroContext
{
    public interface IMacroContextService
    {
        void ShowContextMenu(CubaseMacro macro, MacroButton macroButton);
    }
}
