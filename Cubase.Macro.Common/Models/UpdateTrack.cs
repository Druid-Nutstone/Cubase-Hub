namespace Cubase.Macro.Common.Models
{
    public class UpdateTrack
    {
        public string Id { get; set; }

        public int Value { get; set; }

        public double ValueDouble { get; set; }

        public TrackUpdateValueType TrackValueType { get; set; }
    }

    public enum TrackUpdateValueType
    {
        Record = 0,
        Solo = 1,
        Mute = 2,
        Selected = 3,
        Volume = 4,
        ReadAutomation = 5,
        WriteAutomation = 6,
        Unknown = 99
    }
}
