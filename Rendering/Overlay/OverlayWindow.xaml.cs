using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using CursorTrail.Core.Interfaces;
using CursorTrail.Rendering.Engine;
using CursorTrail.Rendering.Loop;

namespace CursorTrail.Rendering.Overlay;

public partial class OverlayWindow : Window
{
    private readonly TrailRenderer _renderer;
    private readonly RenderLoop _renderLoop;
    private bool _isDisposed;
    private bool _isInitialized;
    private DateTime _lastUpdateTime;

    public OverlayWindow()
    {
        InitializeComponent();

        _renderer = new TrailRenderer();
        _renderLoop = new RenderLoop();
        _lastUpdateTime = DateTime.Now;

        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;

        RenderCanvas.Background = Brushes.Transparent;
        RenderCanvas.SizeChanged += (s, e) => _isInitialized = true;
        
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;

        var source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        source?.AddHook(WndProc);

        var windowInfo = GetWindowLong(new WindowInteropHelper(this).Handle, GWL_EXSTYLE);
        SetWindowLong(new WindowInteropHelper(this).Handle, GWL_EXSTYLE, windowInfo | WS_EX_TRANSPARENT | WS_EX_LAYERED);

        _renderLoop.Rendering += OnRendering;
        _renderLoop.Start();
    }

    private DateTime _lastFrameTime = DateTime.Now;

    private void OnRendering(object? sender, EventArgs e)
    {
        if (!_isInitialized)
            return;

        var now = DateTime.Now;
        var delta = now - _lastFrameTime;
        _lastFrameTime = now;

        Dispatcher.Invoke(() =>
        {
            _renderer.Tick(delta);

            var visual = new DrawingVisual();
            using (var ctx = visual.RenderOpen())
            {
                _renderer.Render(ctx);
            }

            // Account for DPI scaling when creating the bitmap so particle positions match screen coordinates.
            var dpiTransform = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformToDevice ?? new System.Windows.Media.Matrix(1, 0, 0, 1, 0, 0);
            var pixelWidth = (int)Math.Ceiling(RenderCanvas.ActualWidth * dpiTransform.M11);
            var pixelHeight = (int)Math.Ceiling(RenderCanvas.ActualHeight * dpiTransform.M22);
            if (pixelWidth <= 0 || pixelHeight <= 0)
                return;

            var dpiX = 96.0 * dpiTransform.M11;
            var dpiY = 96.0 * dpiTransform.M22;

            var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpiX, dpiY, PixelFormats.Pbgra32);
            bitmap.Render(visual);

            var image = new Image
            {
                Source = bitmap,
                Width = RenderCanvas.ActualWidth,
                Height = RenderCanvas.ActualHeight
            };

            RenderCanvas.Children.Clear();
            RenderCanvas.Children.Add(image);
        });
    }

    public void UpdateCursorPosition(Core.Models.Point position)
    {
        // Convert physical screen pixels (mouse hook) to WPF device-independent units so positions align with the overlay canvas.
        var source = PresentationSource.FromVisual(this);
        var transformFromDevice = source?.CompositionTarget?.TransformFromDevice ?? new System.Windows.Media.Matrix(1, 0, 0, 1, 0, 0);
        var wpfPoint = transformFromDevice.Transform(new System.Windows.Point(position.X, position.Y));

        var offsetX = wpfPoint.X - SystemParameters.VirtualScreenLeft;
        var offsetY = wpfPoint.Y - SystemParameters.VirtualScreenTop;
        _renderer.SetCursorPosition(new Core.Models.Point(offsetX, offsetY));
    }

    public void ApplyConfig(Core.Models.TrailConfig config)
    {
        _renderer.ApplyConfig(config);
    }

    public void SetEnabled(bool enabled)
    {
        _renderer.IsEnabled = enabled;
        if (!enabled)
        {
            _renderer.Reset();
        }
    }

    public ITrailRenderer GetRenderer() => _renderer;

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_NCHITTEST)
        {
            handled = true;
            return new IntPtr(HTTRANSPARENT);
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _renderLoop.Stop();
        _renderLoop.Rendering -= OnRendering;
        _renderer.Dispose();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~OverlayWindow()
    {
        Dispose();
    }

    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int WM_NCHITTEST = 0x0084;
    private const int HTTRANSPARENT = -1;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);
}