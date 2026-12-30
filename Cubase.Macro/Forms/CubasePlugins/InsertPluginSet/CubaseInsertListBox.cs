namespace Cubase.Macro.Forms.CubasePlugins.InsertPluginSet
{
    public class CubaseInsertListBox : ListBox
    {
        public CubaseInsertListBox() : base()
        {

        }

        public void AddMessage(string message)
        {
            this.BeginUpdate();
            try
            {
                int index = this.Items.Add(message);
                this.TopIndex = index;
            }
            finally
            {
                this.EndUpdate();
            }
        }
    }
}
