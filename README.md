# SendToChat

Small Windows helper that sends selected text from the active app to an existing chat browser window.

## Gestures

- Double middle-click: copy selected text, paste it into the target chat window, and leave focus there.
- Triple middle-click: copy selected text, paste it into the target chat window, then return focus to the source window.

Target windows are found by visible top-level window title, in this priority order:

1. Gemini
2. ChatGPT
3. Claude

## Build

Requires the .NET 8 SDK on Windows.

```bash
dotnet build
```

Run:

```bash
dotnet run --project SendToChat
```

Publish a self-contained executable:

```bash
dotnet publish SendToChat -c Release -r win-x64 --self-contained true
```

Expected executable:

```txt
SendToChat/bin/Release/net8.0-windows/win-x64/publish/SendToChat.exe
```

## Privacy and security

- **No network access.** SendToChat does not send telemetry or connect to the internet.
- **Clipboard access.** Each gesture reads your current selection via the clipboard and may temporarily replace clipboard text. Avoid using the gesture while sensitive data (passwords, tokens) is selected or on the clipboard.
- **Text-only clipboard restore.** Non-text clipboard formats (images, files) are not preserved when clipboard text is restored.
- **Global middle-click hook.** The app installs a low-level mouse hook to detect double/triple middle-clicks. It counts middle-clicks only; it does not log mouse position or other buttons. Some antivirus or enterprise tools may flag hooking applications.
- **Middle-click suppression.** By default, middle-clicks are suppressed while SendToChat is running to avoid browser autoscroll during gestures. This can interfere with middle-click elsewhere (for example, open link in new tab, pan in CAD tools).
- **Window title matching.** Target chat windows are chosen by visible window title substring (`Gemini`, `ChatGPT`, `Claude`). A differently titled or malicious window with a matching title could receive pasted text. Keep only trusted browser windows open.
- **Elevation.** If the source or target app runs as Administrator, run SendToChat as Administrator too; otherwise focus and paste may fail silently.

## Limitations

- Multiple browser tabs with similar titles: the first matching visible window wins.
- Timing uses fixed delays; very slow machines or heavy apps may need code changes in `AppSettings`.
- `AutoSubmit` and `PromptPrefix` exist in `AppSettings.cs` but are not exposed in a config file yet.

## Exiting the app

SendToChat runs as a hidden background window with no tray icon. To stop it, end the **SendToChat** process in Task Manager or close it from the Details tab.

## Notes

- Keep the chat input focused or previously focused in the target browser window for the MVP.
- If source or target applications are running as Administrator, run SendToChat as Administrator too.
- The MVP restores text clipboard contents only; non-text clipboard formats are ignored.
- Middle-clicks are suppressed by default while the app is running to avoid browser autoscroll during gestures.

## License

MIT. See [LICENSE](LICENSE).
