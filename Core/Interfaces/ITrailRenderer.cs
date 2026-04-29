using CursorTrail.Core.Models;

namespace CursorTrail.Core.Interfaces;

public interface ITrailRenderer : IDisposable
{
    void Update(Point cursorPos, TimeSpan delta);
    void Reset();
    void ApplyConfig(TrailConfig config);
    bool IsEnabled { get; set; }
}