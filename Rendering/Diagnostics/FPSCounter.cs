using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CursorTrail.Rendering.Diagnostics;

public sealed class FPSCounter : TextBlock
{
    private int _frameCount;
    private DateTime _lastUpdateTime;
    private double _currentFPS;
    private readonly Queue<double> _fpsHistory;
    private const int HistorySize = 60;

    public double CurrentFPS => _currentFPS;

    public FPSCounter()
    {
        _fpsHistory = new Queue<double>(HistorySize);
        Foreground = Brushes.LimeGreen;
        FontSize = 14;
        FontFamily = new FontFamily("Consolas");
        Text = "FPS: --";

        _lastUpdateTime = DateTime.Now;
    }

    public void Update()
    {
        _frameCount++;
        var now = DateTime.Now;
        var elapsed = now - _lastUpdateTime;

        if (elapsed.TotalSeconds >= 1.0)
        {
            _currentFPS = _frameCount / elapsed.TotalSeconds;
            _frameCount = 0;
            _lastUpdateTime = now;

            _fpsHistory.Enqueue(_currentFPS);
            if (_fpsHistory.Count > HistorySize)
            {
                _fpsHistory.Dequeue();
            }

            Dispatcher.Invoke(() =>
            {
                Text = $"FPS: {_currentFPS:F1}";
                Foreground = _currentFPS >= 55 ? Brushes.LimeGreen : 
                             _currentFPS >= 30 ? Brushes.Yellow : Brushes.Red;
            });
        }
    }

    public double GetAverageFPS()
    {
        if (_fpsHistory.Count == 0)
            return 0;

        return _fpsHistory.Average();
    }
}