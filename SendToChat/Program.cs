using System.Windows.Forms;

namespace SendToChat;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HotkeyWindow(new AppSettings()));
    }
}
