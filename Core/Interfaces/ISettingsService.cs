using CursorTrail.Core.Models;

namespace CursorTrail.Core.Interfaces;

public sealed class SettingsChangedEventArgs : EventArgs
{
    public AppSettings OldSettings { get; }
    public AppSettings NewSettings { get; }

    public SettingsChangedEventArgs(AppSettings oldSettings, AppSettings newSettings)
    {
        OldSettings = oldSettings ?? throw new ArgumentNullException(nameof(oldSettings));
        NewSettings = newSettings ?? throw new ArgumentNullException(nameof(newSettings));
    }
}

public interface ISettingsService : IDisposable
{
    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
    AppSettings Current { get; }
    event EventHandler<SettingsChangedEventArgs>? Changed;
}