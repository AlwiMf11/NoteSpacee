using NoteSpace.Data;
using NoteSpace.Forms;

namespace NoteSpace;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            DatabaseHelper.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Database gagal dibuat:\n" + ex.Message,
                "NoteSpace", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }
}
