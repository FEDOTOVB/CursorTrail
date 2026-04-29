using CursorTrail.Core.Models;

namespace CursorTrail.Rendering.Animation;

public static class EasingFunctions
{
    public static double Linear(double t) => t;

    public static double QuadIn(double t) => t * t;

    public static double QuadOut(double t) => -t * (t - 2);

    public static double QuadInOut(double t)
    {
        if (t < 0.5)
            return 2 * t * t;
        return -2 * (t - 1) * (t - 1) + 1;
    }

    public static double CubicInOut(double t)
    {
        if (t < 0.5)
            return 4 * t * t * t;
        return 1 - Math.Pow(-2 * t + 2, 3) / 2;
    }

    public static double SineOut(double t) => Math.Sin(t * Math.PI / 2);

    public static Func<double, double> FromEasingType(EasingType type) => type switch
    {
        EasingType.Linear => Linear,
        EasingType.QuadIn => QuadIn,
        EasingType.QuadOut => QuadOut,
        EasingType.QuadInOut => QuadInOut,
        EasingType.CubicInOut => CubicInOut,
        EasingType.SineOut => SineOut,
        _ => Linear
    };

    public static double Apply(EasingType type, double t) => FromEasingType(type)(t);
}