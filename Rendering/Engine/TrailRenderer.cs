using System.Windows.Media;
using CursorTrail.Core.Interfaces;
using CursorTrail.Core.Models;
using CursorTrail.Rendering.Animation;
using CursorTrail.Rendering.Engine;
using WpfColor = System.Windows.Media.Color;
using WpfPoint = System.Windows.Point;

namespace CursorTrail.Rendering.Engine;

public sealed class TrailRenderer : ITrailRenderer
{
    private readonly ParticlePool _particlePool;

    private TrailConfig _config;
    private bool _isEnabled = true;
    private Core.Models.Point _cursorPosition;
    private Func<double, double> _easingFunction;
    private bool _hasCursorPosition;

    public bool IsEnabled
    {
        get => _isEnabled;
        set => _isEnabled = value;
    }

    public TrailRenderer()
    {
        _particlePool = new ParticlePool(2000);
        _config = TrailConfig.Default;
        _easingFunction = EasingFunctions.FromEasingType(_config.Easing);
    }

    public void ApplyConfig(TrailConfig config)
    {
        _config = config;
        _easingFunction = EasingFunctions.FromEasingType(config.Easing);
    }

    public void SetCursorPosition(Core.Models.Point position)
    {
        _cursorPosition = position;
        _hasCursorPosition = true;
    }

    public void Tick(TimeSpan delta)
    {
        if (!_isEnabled)
            return;

        if (_hasCursorPosition)
        {
            SpawnParticlesDirect(_cursorPosition);
            _hasCursorPosition = false;
        }

        UpdateParticles(delta);
    }

    public void Update(Core.Models.Point cursorPos, TimeSpan delta)
    {
        SetCursorPosition(cursorPos);
        Tick(delta);
    }

    private void SpawnParticlesDirect(Core.Models.Point cursorPos)
    {
        var particleCount = (int)(_config.Density * 2);
        particleCount = Math.Clamp(particleCount, 3, 20);

        for (int i = 0; i < particleCount; i++)
        {
            var particle = _particlePool.Acquire();
            particle.Reset(
                cursorPos,
                new Vector(
                    (Random.Shared.NextSingle() - 0.5f) * 80,
                    (Random.Shared.NextSingle() - 0.5f) * 80
                ),
                0.6f + Random.Shared.NextSingle() * 0.6f,
                _config.Opacity,
                3.0f + Random.Shared.NextSingle() * 4.0f
            );
        }
    }

    private void UpdateParticles(TimeSpan delta)
    {
        var activeParticles = _particlePool.GetActiveParticles();
        for (int i = activeParticles.Length - 1; i >= 0; i--)
        {
            var particle = activeParticles[i];
            particle.Update(delta);

            if (!particle.IsAlive)
            {
                _particlePool.Release(particle);
            }
        }
    }

    public void Render(DrawingContext ctx)
    {
        if (!_isEnabled)
            return;

        var activeParticles = _particlePool.GetActiveParticles();
        if (activeParticles.IsEmpty)
            return;

        for (int i = 0; i < activeParticles.Length; i++)
        {
            var particle = activeParticles[i];
            var lifeRatio = _easingFunction(particle.LifeRatio);
            var size = particle.Size * lifeRatio;
            var alpha = (byte)(particle.Alpha * lifeRatio);

            if (size < 0.5 || alpha < 5)
                continue;

            var brush = new SolidColorBrush(WpfColor.FromArgb(
                alpha,
                _config.AccentColor.R,
                _config.AccentColor.G,
                _config.AccentColor.B
            ));

            ctx.DrawEllipse(brush, null, new WpfPoint(particle.Position.X, particle.Position.Y), size, size);
        }
    }

    public void Reset()
    {
        _particlePool.Clear();
        _hasCursorPosition = false;
    }

    public void Dispose()
    {
        Reset();
        GC.SuppressFinalize(this);
    }
}