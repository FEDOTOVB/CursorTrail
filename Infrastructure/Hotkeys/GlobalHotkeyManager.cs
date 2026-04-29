using System.Runtime.InteropServices;
using System.Windows.Interop;
using CursorTrail.Core.Models;

namespace CursorTrail.Infrastructure.Hotkeys;

public sealed class ToggleEventArgs : EventArgs
{
    public bool IsEnabled { get; }

    public ToggleEventArgs(bool isEnabled)
    {
        IsEnabled = isEnabled;
    }
}

public sealed class GlobalHotkeyManager : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const int HOTKEY_ID = 0x0001;

    private IntPtr _windowHandle = IntPtr.Zero;
    private HwndSource? _source;
    private bool _isRegistered;
    private bool _isDisposed;

    public event EventHandler<ToggleEventArgs>? Toggled;

    public void Initialize(IntPtr windowHandle)
    {
        if (_isRegistered)
            throw new InvalidOperationException("Hotkey manager already initialized");

        _windowHandle = windowHandle;
        _source = HwndSource.FromHwnd(windowHandle);
        _source?.AddHook(WndProc);
        RegisterHotkey();
    }

    public void Initialize(Window window)
    {
        var helper = new WindowInteropHelper(window);
        Initialize(helper.Handle);
    }

    private void RegisterHotkey()
    {
        if (_windowHandle == IntPtr.Zero)
            throw new InvalidOperationException("Window handle not set");

        var modifiers = MOD_CONTROL | MOD_SHIFT;
        uint vk = 0x54; // T key

        if (!RegisterHotKey(_windowHandle, HOTKEY_ID, modifiers, vk))
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException($"Failed to register hotkey. Error code: {error}");
        }

        _isRegistered = true;
    }

    public void UnregisterHotkey()
    {
        if (_isRegistered && _windowHandle != IntPtr.Zero)
        {
            UnregisterHotKey(_windowHandle, HOTKEY_ID);
            _isRegistered = false;
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            Toggled?.Invoke(this, new ToggleEventArgs(true));
            handled = true;
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        UnregisterHotkey();
        _source?.RemoveHook(WndProc);
        _source = null;
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~GlobalHotkeyManager()
    {
        Dispose();
    }

    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}