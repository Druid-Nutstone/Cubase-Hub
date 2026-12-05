namespace Cubase.Macro.Common.Models
{
    public class MidiKeyCommandCollection : List<MidiKey>
    {
        public List<MidiKey> Filter(string text)
        {
            return this.Where(c => c.Category.Contains(text, StringComparison.OrdinalIgnoreCase)
                              || c.Command.Contains(text, StringComparison.OrdinalIgnoreCase)
                              || c.Description.Contains(text, StringComparison.OrdinalIgnoreCase))
                              .Distinct()
                              .ToList();

        }

        public List<MidiKey> FilterByCategory(string category)
        {
            return this.Where(x => x.Category.Equals(category)).ToList();
        }
    }

    public class MidiKey
    {
        public string Category { get; set; }

        public string Command { get; set; }

        public string Description { get; set; }

        public string Name { get; set; }

        public int Channel { get; set; }

        public int Note { get; set; }
    }
}
