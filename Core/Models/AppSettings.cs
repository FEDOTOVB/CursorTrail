using System.Text.Json.Serialization;

namespace CursorTrail.Core.Models;

public sealed record AppSettings
{
    public TrailConfig Trail { get; init; }
    public HotkeyConfig Hotkey { get; init; }
    public string SettingsVersion { get; init; }

    public AppSettings()
    {
        Trail = TrailConfig.Default;
        Hotkey = HotkeyConfig.Default;
        SettingsVersion = "1.0";
    }

    public AppSettings(TrailConfig trail, HotkeyConfig hotkey, string settingsVersion = "1.0")
    {
        Trail = trail ?? throw new ArgumentNullException(nameof(trail));
        Hotkey = hotkey ?? throw new ArgumentNullException(nameof(hotkey));
        SettingsVersion = settingsVersion ?? "1.0";
    }

    public static AppSettings Default => new();
}