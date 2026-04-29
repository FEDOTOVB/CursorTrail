using CursorTrail.Core.Models;

namespace CursorTrail.Rendering.Engine;

public sealed class Particle
{
    public Core.Models.Point Position;
    public Vector Velocity;
    public float Life;
    public float MaxLife;
    public byte Alpha;
    public float Size;

    public bool IsAlive => Life > 0;

    public void Reset(Core.Models.Point position, Vector velocity, float life, byte alpha, float size)
    {
        Position = position;
        Velocity = velocity;
        Life = life;
        MaxLife = life;
        Alpha = alpha;
        Size = size;
    }

    public void Update(TimeSpan delta)
    {
        if (Life <= 0)
            return;

        Life -= (float)delta.TotalSeconds;

        Position = new Core.Models.Point(
            Position.X + Velocity.X * (float)delta.TotalSeconds,
            Position.Y + Velocity.Y * (float)delta.TotalSeconds
        );
    }

    public float LifeRatio => MaxLife > 0 ? Math.Clamp(Life / MaxLife, 0, 1) : 0;
}

public struct Vector
{
    public float X;
    public float Y;

    public Vector(float x, float y)
    {
        X = x;
        Y = y;
    }

    public static Vector Zero => new(0, 0);

    public float Length => MathF.Sqrt(X * X + Y * Y);

    public Vector Normalized()
    {
        var len = Length;
        return len > 0 ? new Vector(X / len, Y / len) : Zero;
    }

    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector operator *(Vector v, float s) => new(v.X * s, v.Y * s);
}