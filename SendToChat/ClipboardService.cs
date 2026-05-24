using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SendToChat;

public sealed class ClipboardSnapshot
{
    public bool HadText { get; init; }
    public string? Text { get; init; }
}

public static class ClipboardService
{
    public static ClipboardSnapshot CaptureTextSnapshot()
    {
        try
        {
            if (Clipboard.ContainsText())
            {
                return new ClipboardSnapshot
                {
                    HadText = true,
                    Text = Clipboard.GetText()
                };
            }
        }
        catch (ExternalException)
        {
        }

        return new ClipboardSnapshot();
    }

    public static void RestoreTextSnapshot(ClipboardSnapshot snapshot)
    {
        try
        {
            if (snapshot.HadText && snapshot.Text is not null)
            {
                Clipboard.SetText(snapshot.Text);
            }
            else
            {
                Clipboard.Clear();
            }
        }
        catch (ExternalException)
        {
        }
    }

    public static string? TryCopySelectedText(int timeoutMs)
    {
        InputSimulator.WaitForHotkeyModifiersReleased();

        try
        {
            Clipboard.Clear();
        }
        catch (ExternalException)
        {
            return null;
        }

        InputSimulator.Copy();

        var stopwatch = Stopwatch.StartNew();
        while (stopwatch.ElapsedMilliseconds < timeoutMs)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    var text = Clipboard.GetText();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }
            }
            catch (ExternalException)
            {
            }

            Application.DoEvents();
            Thread.Sleep(40);
        }

        return null;
    }
}
