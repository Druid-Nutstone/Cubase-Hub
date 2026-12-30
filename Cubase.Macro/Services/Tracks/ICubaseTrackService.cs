using Cubase.Macro.Common.Models;

namespace Cubase.Macro.Services.Tracks
{
    public interface ICubaseTrackService
    {
        bool SetTrackValue(TrackUpdateValueType valueType, string id, bool? onOff, double? valueDouble = null, bool checkForUpdate = true);
    }
}
