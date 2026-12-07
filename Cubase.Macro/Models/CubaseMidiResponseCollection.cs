namespace Cubase.Macro.Models
{
    public class CubaseMidiResponseCollection : List<CubaseMidiResponse>
    {
        public void AddResponse(CubaseMidiResponse midiResponse)
        {
            var currentMidiResponse = this.GetCommand(midiResponse.Name);
            if (currentMidiResponse == null)
            {
                this.Add(midiResponse);
                return;
            }
            currentMidiResponse.Value = midiResponse.Value;
        }

        public bool CommandExists(string name)
        {
            return this.Any(x => x.Name == name);
        }

        public CubaseMidiResponse? GetCommand(string name)
        {
            return this.FirstOrDefault(x => x.Name == name);

        }
    }
}
