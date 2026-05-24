using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SendToChat;

public sealed class MouseGestureHook : IDisposable
{
    private readonly NativeMethods.LowLevelMouseProc _mouseProc;
    private readonly Action _onDoubleMiddleClick;
    private readonly Action _onTripleMiddleClick;
    private readonly bool _suppressMiddleMouseClicks;
    private readonly System.Windows.Forms.Timer _gestureTimer;
    private IntPtr _hookHandle;
    private int _middleClickCount;
    private bool _disposed;

    public MouseGestureHook(
        int gestureTimeoutMs,
        bool suppressMiddleMouseClicks,
        Action onDoubleMiddleClick,
        Action onTripleMiddleClick)
    {
        _mouseProc = HookCallback;
        _suppressMiddleMouseClicks = suppressMiddleMouseClicks;
        _onDoubleMiddleClick = onDoubleMiddleClick;
        _onTripleMiddleClick = onTripleMiddleClick;
        _gestureTimer = new System.Windows.Forms.Timer
        {
            Interval = gestureTimeoutMs
        };
        _gestureTimer.Tick += OnGestureTimerTick;
    }

    public void Start()
    {
        if (_hookHandle != IntPtr.Zero)
        {
            return;
        }

        using var currentProcess = Process.GetCurrentProcess();
        var moduleHandle = NativeMethods.GetModuleHandle(currentProcess.MainModule?.ModuleName);

        _hookHandle = NativeMethods.SetWindowsHookEx(
            NativeMethods.WH_MOUSE_LL,
            _mouseProc,
            moduleHandle,
            0);

        if (_hookHandle == IntPtr.Zero)
        {
            var errorCode = Marshal.GetLastWin32Error();
            throw new Win32Exception(errorCode, "Failed to install middle mouse gesture hook.");
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _gestureTimer.Stop();
        _gestureTimer.Dispose();

        if (_hookHandle != IntPtr.Zero)
        {
            NativeMethods.UnhookWindowsHookEx(_hookHandle);
            _hookHandle = IntPtr.Zero;
        }

        _disposed = true;
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam.ToInt32() == NativeMethods.WM_MBUTTONDOWN)
        {
            RegisterMiddleClick();

            if (_suppressMiddleMouseClicks || _middleClickCount >= 2)
            {
                return (IntPtr)1;
            }
        }

        return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    private void RegisterMiddleClick()
    {
        _middleClickCount++;
        _gestureTimer.Stop();
        _gestureTimer.Start();
    }

    private void OnGestureTimerTick(object? sender, EventArgs e)
    {
        _gestureTimer.Stop();

        var clickCount = _middleClickCount;
        _middleClickCount = 0;

        if (clickCount == 2)
        {
            _onDoubleMiddleClick();
        }
        else if (clickCount >= 3)
        {
            _onTripleMiddleClick();
        }
    }
}
