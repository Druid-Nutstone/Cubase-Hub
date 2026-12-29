namespace Cubase.Macro.Common.Models
{
    public class TrackCollection : List<Track>
    {
        public void UpdateTrack(Track track)
        {
            var trackToUpdate = this.FirstOrDefault(x => x.Id == track.Id);
            if (trackToUpdate == null)
            {
                trackToUpdate = new Track() { Id = track.Id, Mute = track.Mute, Name = track.Name, Solo = track.Solo, TrackType = track.TrackType, Volume = track.Volume };
                this.Add(trackToUpdate);
                return;
            }
            else
            {
                this[this.FindIndex(x => x.Id == trackToUpdate.Id)] = track;
            }
        }

        public double GetTrackVolume(string trackId)
        {
            var track = this.FirstOrDefault(x => x.Id == trackId);
            return track != null ? track.Volume : 0;
        }

        public List<Track> GetActiveTracks()
        {
            return this.Where(x => x.Selected).ToList();
        }

        public Track? GetTrackById(string id)
        {
            return this.FirstOrDefault(x => x.Id == id);
        }

        public List<Track> GetSelectedTracks()
        {
            return this.Where(x => x.Selected).ToList();
        }

        public Track? GetTrackByName(string name)
        {
            return this.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<Track> GetTracksByName(List<string> names)
        {
            if (names == null || names.Count == 0)
            {
                return new List<Track>();
            }

            var nameSet = new HashSet<string>(
                names.Where(n => n != null),
                StringComparer.OrdinalIgnoreCase);

            return this
                .Where(track => track.Name != null && nameSet.Contains(track.Name))
                .ToList();
        }
    }

    public class Track
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string TrackType { get; set; }

        public bool Mute { get; set; }

        public bool Solo { get; set; }

        public bool RecordEnable { get; set; }

        public bool Selected { get; set; }

        public bool ReadAutomation { get; set; }

        public bool WriteAutomation { get; set; }

        public double Volume { get; set; }

    }
}
