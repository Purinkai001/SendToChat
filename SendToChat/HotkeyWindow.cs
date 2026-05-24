using System.Drawing;
using System.Windows.Forms;

namespace SendToChat;

public sealed class HotkeyWindow : Form
{
    private readonly AppSettings _settings;
    private MouseGestureHook? _mouseGestureHook;
    private bool _handlingHotkey;

    public HotkeyWindow(AppSettings settings)
    {
        _settings = settings;

        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        WindowState = FormWindowState.Minimized;
        Opacity = 0;
        Size = new Size(0, 0);
        Text = "SendToChat";
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        StartMouseGestures();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Hide();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _mouseGestureHook?.Dispose();
        base.OnFormClosed(e);
    }

    private void StartMouseGestures()
    {
        if (_mouseGestureHook is not null)
        {
            return;
        }

        try
        {
            _mouseGestureHook = new MouseGestureHook(
                _settings.MiddleClickGestureTimeoutMs,
                _settings.SuppressMiddleMouseClicks,
                () => BeginInvoke((MethodInvoker)(() => SendSelectionToChat(returnToSource: false))),
                () => BeginInvoke((MethodInvoker)(() => SendSelectionToChat(returnToSource: true))));
            _mouseGestureHook.Start();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "SendToChat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void SendSelectionToChat(bool returnToSource)
    {
        if (_handlingHotkey)
        {
            return;
        }

        _handlingHotkey = true;
        try
        {
            ChatTarget.SendSelectionToChat(returnToSource, _settings);
        }
        finally
        {
            _handlingHotkey = false;
        }
    }
}
