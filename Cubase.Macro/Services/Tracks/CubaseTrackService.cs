using Cubase.Macro.Common.Models;
using Cubase.Macro.Services.Midi;
using System.Diagnostics;

namespace Cubase.Macro.Services.Tracks
{
    public class CubaseTrackService : ICubaseTrackService
    {

        private readonly IMidiService midiService;

        public CubaseTrackService(IMidiService midiService)
        {
            this.midiService = midiService;
        }

        public bool SetTrackValue(TrackUpdateValueType valueType, string id, bool? onOff, double? valueDouble = null, bool checkForUpdate = true)
        {
            var updateVal = new UpdateTrack()
            {
                Id = id,
                Value = onOff.HasValue ? (onOff.Value ? 1 : 0) : -1,
                ValueDouble = valueDouble.HasValue ? valueDouble.Value : -1,
                TrackValueType = valueType
            };

            this.midiService.SendSysExMessage<UpdateTrack>(Models.MidiCommand.UpdateTrack, updateVal);
            if (checkForUpdate)
            {
                return this.WaitUntil(() =>
                {
                    var track = this.midiService.TrackCollection.GetTrackById(id);
                    if (track != null)
                    {
                        switch (valueType)
                        {
                            case TrackUpdateValueType.Record:
                                return track.RecordEnable == onOff;
                            case TrackUpdateValueType.Mute:
                                return track.Mute == onOff;
                            case TrackUpdateValueType.Solo:
                                return track.Solo == onOff;
                            case TrackUpdateValueType.Selected:
                                return track.Selected == onOff;
                            case TrackUpdateValueType.ReadAutomation:
                                return track.ReadAutomation == onOff;
                            case TrackUpdateValueType.WriteAutomation:
                                return track.WriteAutomation == onOff;
                            case TrackUpdateValueType.Volume:
                                return track.Volume == valueDouble;
                            default:
                                return false;
                        }
                    }
                    else
                    {
                        throw new Exception($"Track with id {id} does not exist");
                    }
                }, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(100));
            }
            else
            {
                return true;
            }
        }



        private bool WaitUntil(
            Func<bool> condition,
            TimeSpan timeout,
            TimeSpan? pollInterval = null)
        {
            ArgumentNullException.ThrowIfNull(condition);

            if (condition())
            {
                return true;
            }

            TimeSpan interval = pollInterval ?? TimeSpan.FromMilliseconds(50);
            var stopwatch = Stopwatch.StartNew();

            Task<bool> task = Task.Run(() =>
            {
                while (stopwatch.Elapsed < timeout)
                {
                    if (condition())
                    {
                        return true;
                    }

                    TimeSpan remaining = timeout - stopwatch.Elapsed;
                    if (remaining <= TimeSpan.Zero)
                    {
                        break;
                    }

                    Thread.Sleep(remaining < interval ? remaining : interval);
                }

                return condition();
            });

            return task.GetAwaiter().GetResult();
        }
    }
}
