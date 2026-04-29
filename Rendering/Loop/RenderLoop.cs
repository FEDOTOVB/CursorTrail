namespace CursorTrail.Rendering.Loop;

public sealed class RenderLoop : IDisposable
{
    private bool _isRunning;
    private bool _isDisposed;
    private readonly object _lock = new();

    public event EventHandler? Rendering;

    public void Start()
    {
        lock (_lock)
        {
            if (_isRunning)
                return;

            _isRunning = true;
            System.Windows.Media.CompositionTarget.Rendering += OnRendering;
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            if (!_isRunning)
                return;

            _isRunning = false;
            System.Windows.Media.CompositionTarget.Rendering -= OnRendering;
        }
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        Rendering?.Invoke(this, e);
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        Stop();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~RenderLoop()
    {
        Dispose();
    }
}