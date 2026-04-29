using System.Text.Json.Serialization;

namespace CursorTrail.Core.Models;

[Flags]
public enum KeyModifiers
{
    None = 0,
    Alt = 1,
    Control = 2,
    Shift = 4,
    Win = 8
}

public sealed record HotkeyConfig
{
    public int VirtualKey { get; init; }
    public KeyModifiers Modifiers { get; init; }

    public HotkeyConfig()
    {
        VirtualKey = 0;
        Modifiers = KeyModifiers.Control | KeyModifiers.Shift;
    }

    public HotkeyConfig(int virtualKey, KeyModifiers modifiers)
    {
        if (virtualKey < 0 || virtualKey > 255)
            throw new ArgumentOutOfRangeException(nameof(virtualKey), "VirtualKey must be between 0 and 255");

        VirtualKey = virtualKey;
        Modifiers = modifiers;
    }

    public static HotkeyConfig Default => new();

    public bool IsEmpty => VirtualKey == 0;
}