using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Midi
{
    public interface IRemoteMidiService
    {
        bool ProcessRemoteMidiCommand(CubaseKeyCommand cubaseKeyCommand, Action<string> onError);

        bool RunMidi(CubaseKeyCommand cubaseKeyCommand, Action<string> onError);
    }
}
