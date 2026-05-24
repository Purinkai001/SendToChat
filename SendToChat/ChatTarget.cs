using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SendToChat;

public static class ChatTarget
{
    public static void SendSelectionToChat(bool returnToSource, AppSettings settings)
    {
        var originalWindow = NativeMethods.GetForegroundWindow();
        var snapshot = ClipboardService.CaptureTextSnapshot();

        try
        {
            var selectedText = ClipboardService.TryCopySelectedText(settings.CopyTimeoutMs);
            if (string.IsNullOrWhiteSpace(selectedText))
            {
                MessageBox.Show(
                    "No selected text copied.",
                    "SendToChat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var target = WindowFinder.FindFirstByTitleKeywords(settings.TargetWindowKeywords, originalWindow);
            if (target is null)
            {
                MessageBox.Show(
                    "No target chat window found. Open Gemini, ChatGPT, or Claude first.",
                    "SendToChat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var finalText = BuildPrompt(settings.PromptPrefix, selectedText);

            NativeMethods.SetForegroundWindow(target.Handle);
            Thread.Sleep(settings.WindowActivateDelayMs);

            Clipboard.SetText(finalText);
            InputSimulator.Paste();

            if (settings.AutoSubmit)
            {
                InputSimulator.Enter();
            }

            Thread.Sleep(150);

            if (returnToSource && originalWindow != IntPtr.Zero)
            {
                NativeMethods.SetForegroundWindow(originalWindow);
            }
        }
        catch (ExternalException)
        {
            MessageBox.Show(
                "Clipboard access failed. Try again after the current application releases the clipboard.",
                "SendToChat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            if (settings.RestoreClipboardText)
            {
                ClipboardService.RestoreTextSnapshot(snapshot);
            }
        }
    }

    private static string BuildPrompt(string promptPrefix, string selectedText)
    {
        if (string.IsNullOrWhiteSpace(promptPrefix))
        {
            return selectedText;
        }

        return $"{promptPrefix.TrimEnd()}{Environment.NewLine}{Environment.NewLine}{selectedText}";
    }
}
