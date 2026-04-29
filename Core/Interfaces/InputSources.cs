using System.Runtime.CompilerServices;
using CursorTrail.Core.Models;

namespace CursorTrail.Core.Interfaces;

public interface IInputSource : IDisposable
{
    IObservable<Core.Models.Point> PositionStream { get; }
    void Start();
    void Stop();
}

public interface IHotkeySource : IDisposable
{
    IObservable<bool> ToggleStream { get; }
    void Register(IntPtr windowHandle);
    void Unregister();
}

public interface IToggleService
{
    bool IsEnabled { get; set; }
    event EventHandler<bool>? Toggled;
    void Enable();
    void Disable();
    void Toggle();
}