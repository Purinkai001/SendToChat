using System.Windows.Forms;

namespace SendToChat;

public static class InputSimulator
{
    public static void WaitForHotkeyModifiersReleased(int timeoutMs = 500)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            if (!IsKeyDown(NativeMethods.VK_CONTROL) && !IsKeyDown(NativeMethods.VK_SHIFT))
            {
                return;
            }

            Application.DoEvents();
            Thread.Sleep(20);
        }
    }

    public static void Copy()
    {
        SendKeys.SendWait("^c");
    }

    public static void Paste()
    {
        SendKeys.SendWait("^v");
    }

    public static void Enter()
    {
        SendKeys.SendWait("{ENTER}");
    }

    private static bool IsKeyDown(int virtualKey)
    {
        return (NativeMethods.GetAsyncKeyState(virtualKey) & 0x8000) != 0;
    }
}
