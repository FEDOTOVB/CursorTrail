using System.Text.Json.Serialization;

namespace CursorTrail.Core.Models;

public sealed record TrailConfig
{
    public Color AccentColor { get; init; }
    public int MaxParticles { get; init; }
    public float Density { get; init; }
    public EasingType Easing { get; init; }
    public byte Opacity { get; init; }

    public TrailConfig()
    {
        AccentColor = new Color(0, 191, 255);
        MaxParticles = 100;
        Density = 1.0f;
        Easing = EasingType.SineOut;
        Opacity = 200;
    }

    public TrailConfig(Color accentColor, int maxParticles, float density, EasingType easing, byte opacity)
    {
        if (maxParticles <= 0 || maxParticles > 10000)
            throw new ArgumentOutOfRangeException(nameof(maxParticles), "MaxParticles must be between 1 and 10000");
        
        if (density < 0.1f || density > 10.0f)
            throw new ArgumentOutOfRangeException(nameof(density), "Density must be between 0.1 and 10.0");
        
        if (opacity == 0)
            throw new ArgumentOutOfRangeException(nameof(opacity), "Opacity must be greater than 0");

        AccentColor = accentColor;
        MaxParticles = maxParticles;
        Density = density;
        Easing = easing;
        Opacity = opacity;
    }

    public static TrailConfig Default => new();
}