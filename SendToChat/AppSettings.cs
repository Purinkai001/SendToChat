namespace SendToChat;

public sealed class AppSettings
{
    public string[] TargetWindowKeywords { get; set; } =
    {
        "Gemini",
        "ChatGPT",
        "Claude"
    };

    public string PromptPrefix { get; set; } = "";

    public bool AutoSubmit { get; set; } = false;

    public int CopyTimeoutMs { get; set; } = 1000;

    public int WindowActivateDelayMs { get; set; } = 150;

    public bool RestoreClipboardText { get; set; } = true;

    public int MiddleClickGestureTimeoutMs { get; set; } = 450;

    public bool SuppressMiddleMouseClicks { get; set; } = true;
}
