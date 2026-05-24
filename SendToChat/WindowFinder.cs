using System.Text;

namespace SendToChat;

public sealed record WindowInfo(IntPtr Handle, string Title);

public static class WindowFinder
{
    public static IReadOnlyList<WindowInfo> GetVisibleWindows()
    {
        var windows = new List<WindowInfo>();

        NativeMethods.EnumWindows((handle, _) =>
        {
            if (!NativeMethods.IsWindowVisible(handle))
            {
                return true;
            }

            var titleLength = NativeMethods.GetWindowTextLength(handle);
            if (titleLength <= 0)
            {
                return true;
            }

            var builder = new StringBuilder(titleLength + 1);
            NativeMethods.GetWindowText(handle, builder, builder.Capacity);

            var title = builder.ToString().Trim();
            if (title.Length > 0)
            {
                windows.Add(new WindowInfo(handle, title));
            }

            return true;
        }, IntPtr.Zero);

        return windows;
    }

    public static WindowInfo? FindFirstByTitleKeywords(IEnumerable<string> keywords)
    {
        return FindFirstByTitleKeywords(keywords, excludedHandle: IntPtr.Zero);
    }

    public static WindowInfo? FindFirstByTitleKeywords(IEnumerable<string> keywords, IntPtr excludedHandle)
    {
        var windows = GetVisibleWindows();

        foreach (var keyword in keywords.Where(keyword => !string.IsNullOrWhiteSpace(keyword)))
        {
            var matches = windows
                .Where(window => window.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var preferred = matches.FirstOrDefault(window => window.Handle != excludedHandle);
            if (preferred is not null)
            {
                return preferred;
            }

            if (matches.Count > 0)
            {
                return matches[0];
            }
        }

        return null;
    }
}
