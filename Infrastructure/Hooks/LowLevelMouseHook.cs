using System.Runtime.InteropServices;
using CursorTrail.Core.Models;

namespace CursorTrail.Infrastructure.Hooks;

public sealed class LowLevelMouseHook : IDisposable
{
    private const int WH_MOUSE_LL = 14;
    private const int WM_MOUSEMOVE = 0x0200;

    private static LowLevelMouseHook? _instance;
    private static readonly object _lock = new();

    private IntPtr _hookId = IntPtr.Zero;
    private bool _isDisposed;

    public event EventHandler<Core.Models.Point>? PositionChanged;

    private readonly HookProc _hookProc;

    public LowLevelMouseHook()
    {
        _hookProc = HookCallback;
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam == (IntPtr)WM_MOUSEMOVE)
        {
            var hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
            var point = new Core.Models.Point(hookStruct.pt.x, hookStruct.pt.y);

            LowLevelMouseHook? instance;
            lock (_lock)
            {
                instance = _instance;
            }

            instance?.PositionChanged?.Invoke(null, point);
        }

        return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }

    public void Start()
    {
        if (_hookId != IntPtr.Zero)
            return;

        using var process = System.Diagnostics.Process.GetCurrentProcess();
        using var module = process.MainModule;
        if (module is null)
            throw new InvalidOperationException("Cannot get main module");

        _hookId = SetWindowsHookEx(WH_MOUSE_LL, _hookProc, GetModuleHandle(module.ModuleName), 0);
        if (_hookId == IntPtr.Zero)
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException($"Failed to install mouse hook. Error code: {error}");
        }

        lock (_lock)
        {
            _instance = this;
        }
    }

    public void Stop()
    {
        if (_hookId != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
        }

        lock (_lock)
        {
            _instance = null;
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        Stop();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~LowLevelMouseHook()
    {
        Dispose();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    public static Core.Models.Point GetCurrentPosition()
    {
        GetCursorPos(out var point);
        return new Core.Models.Point(point.x, point.y);
    }

    private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public uint mouseData;
        public uint flags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
}