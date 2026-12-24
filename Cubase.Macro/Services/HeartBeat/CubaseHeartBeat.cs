using Cubase.Macro.Services.Midi;
using Cubase.Macro.Services.Window;

namespace Cubase.Macro.Services.HeartBeat
{
    public class CubaseHeartBeat : ICubaseHeartBeat
    {
        private readonly IMidiService midiService;
        private readonly IWindowService windowService;

        public CubaseHeartBeat(IMidiService midiService, IWindowService windowService)
        {
            this.midiService = midiService;
            this.windowService = windowService;
        }

        public void WaitForCubaseExit()
        {
            if (windowService.IsCubaseExecutableRunning())
            {
                Task.Run(() =>
                {
                    while (windowService.IsCubaseExecutableRunning())
                    {
                        Thread.Sleep(500);
                    }
                    this.midiService.ShutDown();
                });
            }
        }
    }
}
