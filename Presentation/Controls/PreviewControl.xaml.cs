using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CursorTrail.Core.Models;

namespace CursorTrail.Presentation.Controls;

/// <summary>
/// Interaction logic for PreviewControl.xaml
/// </summary>
public partial class PreviewControl : System.Windows.Controls.UserControl
{
    private readonly DispatcherTimer _debounce;
    private TrailConfig _config;

    public PreviewControl()
    {
        InitializeComponent();
        _debounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _debounce.Tick += (s, e) => { _debounce.Stop(); RenderPreview(); };
        Loaded += (s, e) => RenderPreview();
        DataContextChanged += (s, e) =>
        {
            UnsubscribeFromVm(e.OldValue as Presentation.Settings.SettingsViewModel);

            if (DataContext is TrailConfig cfg)
            {
                _config = cfg;
            }
            else if (DataContext is Presentation.Settings.SettingsViewModel vm)
            {
                _config = vm.ToTrailConfig();
                SubscribeToVm(vm);
            }
            else
            {
                _config = TrailConfig.Default;
            }

            StartDebounce();
        };
    }

    private void SubscribeToVm(Presentation.Settings.SettingsViewModel vm)
    {
        if (vm is null) return;
        vm.PropertyChanged += VmOnPropertyChanged;
    }

    private void UnsubscribeFromVm(Presentation.Settings.SettingsViewModel? vm)
    {
        if (vm is null) return;
        vm.PropertyChanged -= VmOnPropertyChanged;
    }

    private void VmOnPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is Presentation.Settings.SettingsViewModel vm)
        {
            _config = vm.ToTrailConfig();
            StartDebounce();
        }
    }

    private void StartDebounce()
    {
        _debounce.Stop();
        _debounce.Start();
    }

    private void RenderPreview()
    {
        var visual = new DrawingVisual();
        using (var ctx = visual.RenderOpen())
        {
            // Simple preview: draw a fading line of circles
            var center = new System.Windows.Point(PreviewCanvas.ActualWidth / 2, PreviewCanvas.ActualHeight / 2);
            var rnd = new Random(0);
            for (int i = 0; i < Math.Min(50, _config.MaxParticles); i++)
            {
                var t = i / (double)50;
                var offset = 60 * t;
                var p = new System.Windows.Point(center.X + offset, center.Y + Math.Sin(t * Math.PI * 2) * 10);
                var alpha = _config.Opacity * (1 - t) / 255.0;
                var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)(_config.Opacity), _config.AccentColor.R, _config.AccentColor.G, _config.AccentColor.B));
                brush.Freeze();
                ctx.DrawEllipse(brush, null, p, 6 - 4 * t, 6 - 4 * t);
            }
        }

        PreviewCanvas.Children.Clear();
        var host = new System.Windows.FrameworkElementFactory(typeof(System.Windows.Controls.Image));
        var bitmap = new RenderTargetBitmap(Math.Max(1, (int)PreviewCanvas.ActualWidth), Math.Max(1, (int)PreviewCanvas.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var image = new System.Windows.Controls.Image { Source = bitmap, Width = PreviewCanvas.ActualWidth, Height = PreviewCanvas.ActualHeight };
        PreviewCanvas.Children.Add(image);
    }
}
