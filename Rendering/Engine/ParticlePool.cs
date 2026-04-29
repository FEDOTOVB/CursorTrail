using System.Buffers;

namespace CursorTrail.Rendering.Engine;

public sealed class ParticlePool
{
    private readonly Particle[] _particles;
    private readonly int _capacity;
    private int _count;

    public int Capacity => _capacity;
    public int ActiveCount => _count;

    public ParticlePool(int capacity)
    {
        _capacity = capacity;
        _particles = new Particle[capacity];
        for (int i = 0; i < capacity; i++)
        {
            _particles[i] = new Particle();
        }
    }

    public Particle Acquire()
    {
        if (_count >= _capacity)
            return _particles[0];

        var particle = _particles[_count++];
        return particle;
    }

    public void Release(Particle particle)
    {
        if (_count <= 0)
            return;

        var index = Array.IndexOf(_particles, particle);
        if (index >= 0 && index < _count)
        {
            _count--;
            if (index < _count)
            {
                (_particles[index], _particles[_count]) = (_particles[_count], _particles[index]);
            }
        }
    }

    public Span<Particle> GetActiveParticles()
    {
        return new Span<Particle>(_particles, 0, _count);
    }

    public void Clear()
    {
        _count = 0;
    }
}