using CursorTrail.Core.Models;
using CursorTrail.Core.Utils;

namespace CursorTrail.Tests;

public class SettingsSerializationTests : IDisposable
{
    private readonly string _testFilePath;

    public SettingsSerializationTests()
    {
        _testFilePath = Path.Combine(Path.GetTempPath(), $"cursortrail_test_{Guid.NewGuid()}.json");
    }

    public void Dispose()
    {
        if (File.Exists(_testFilePath))
            File.Delete(_testFilePath);
    }

    [Fact]
    public void Serialize_DefaultAppSettings_ProducesValidJson()
    {
        var settings = AppSettings.Default;

        JsonHelper.ToFile(_testFilePath, settings);

        Assert.True(File.Exists(_testFilePath));
        var json = File.ReadAllText(_testFilePath);
        Assert.Contains("\"trail\"", json);
        Assert.Contains("\"hotkey\"", json);
        Assert.Contains("\"settingsVersion\"", json);
    }

    [Fact]
    public void Deserialize_RoundTrip_MatchesOriginal()
    {
        var original = new AppSettings(
            new TrailConfig(new Color(255, 0, 0), 500, 2.5f, EasingType.QuadInOut, 180),
            new HotkeyConfig(0x54, KeyModifiers.Control),
            "1.0"
        );

        JsonHelper.ToFile(_testFilePath, original);
        var restored = JsonHelper.FromFile<AppSettings>(_testFilePath);

        Assert.Equal(original.Trail.AccentColor, restored.Trail.AccentColor);
        Assert.Equal(original.Trail.MaxParticles, restored.Trail.MaxParticles);
        Assert.Equal(original.Trail.Density, restored.Trail.Density);
        Assert.Equal(original.Trail.Easing, restored.Trail.Easing);
        Assert.Equal(original.Trail.Opacity, restored.Trail.Opacity);
        Assert.Equal(original.Hotkey.VirtualKey, restored.Hotkey.VirtualKey);
        Assert.Equal(original.Hotkey.Modifiers, restored.Hotkey.Modifiers);
        Assert.Equal(original.SettingsVersion, restored.SettingsVersion);
    }

    [Fact]
    public void Color_Serialization_ProducesHexFormat()
    {
        var color = new Color(255, 128, 64);
        var json = System.Text.Json.JsonSerializer.Serialize(color, JsonHelper.Options);

        Assert.Equal("\"#FFFF8040\"", json);
    }

    [Fact]
    public void Color_Deserialization_FromHex()
    {
        const string json = "\"#80FF8040\"";
        var color = System.Text.Json.JsonSerializer.Deserialize<Color>(json, JsonHelper.Options);

        Assert.Equal(128, color.A);
        Assert.Equal(255, color.R);
        Assert.Equal(128, color.G);
        Assert.Equal(64, color.B);
    }

    [Fact]
    public void TrailConfig_Validation_ThrowsOnInvalidMaxParticles()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TrailConfig(new Color(), 0, 1.0f, EasingType.Linear, 255));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TrailConfig(new Color(), 10001, 1.0f, EasingType.Linear, 255));
    }

    [Fact]
    public void TrailConfig_Validation_ThrowsOnInvalidDensity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TrailConfig(new Color(), 100, 0.05f, EasingType.Linear, 255));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TrailConfig(new Color(), 100, 15.0f, EasingType.Linear, 255));
    }

    [Fact]
    public void TrailConfig_Validation_ThrowsOnZeroOpacity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TrailConfig(new Color(), 100, 1.0f, EasingType.Linear, 0));
    }

    [Fact]
    public void AppSettings_Default_IsValid()
    {
        var settings = AppSettings.Default;

        Assert.NotNull(settings.Trail);
        Assert.NotNull(settings.Hotkey);
        Assert.Equal("1.0", settings.SettingsVersion);
    }

    [Fact]
    public void EasingType_AllValues_AreValid()
    {
        var values = Enum.GetValues<EasingType>();
        Assert.Contains(EasingType.Linear, values);
        Assert.Contains(EasingType.QuadIn, values);
        Assert.Contains(EasingType.QuadOut, values);
        Assert.Contains(EasingType.QuadInOut, values);
        Assert.Contains(EasingType.CubicInOut, values);
        Assert.Contains(EasingType.SineOut, values);
    }

    [Fact]
    public void HotkeyConfig_IsEmpty_WhenVirtualKeyIsZero()
    {
        var hotkey = new HotkeyConfig(0, KeyModifiers.None);
        Assert.True(hotkey.IsEmpty);

        var hotkeyWithKey = new HotkeyConfig(0x54, KeyModifiers.Control);
        Assert.False(hotkeyWithKey.IsEmpty);
    }

    [Fact]
    public void HotkeyConfig_Validation_ThrowsOnInvalidVirtualKey()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new HotkeyConfig(-1, KeyModifiers.None));
        Assert.Throws<ArgumentOutOfRangeException>(() => new HotkeyConfig(256, KeyModifiers.None));
    }
}