using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CursorTrail.Presentation.Controls;

public partial class ColorPicker : WpfControls.UserControl
{
    public ColorPicker()
    {
        InitializeComponent();
    }

    private bool _isMouseDown;
    private void OnColorSquareMouse(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _isMouseDown = true;
        UpdateColorFromPoint(e.GetPosition(ColorSquare));
    }

    private void OnColorSquareMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_isMouseDown || e.LeftButton != MouseButtonState.Pressed) return;
        UpdateColorFromPoint(e.GetPosition(ColorSquare));
    }

    private void OnHueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        // For simplicity we won't regenerate the color square image here.
    }

    private void UpdateColorFromPoint(System.Windows.Point p)
    {
        var x = Math.Clamp((int)p.X, 0, (int)ColorSquare.ActualWidth - 1);
        var y = Math.Clamp((int)p.Y, 0, (int)ColorSquare.ActualHeight - 1);
        var bmp = ColorSquare.Source as RenderTargetBitmap;
        if (bmp == null) return;
        try
        {
            var rect = new Int32Rect(x, y, 1, 1);
            var pixels = new byte[4];
            bmp.CopyPixels(rect, pixels, 4, 0);
            var r = pixels[2];
            var g = pixels[1];
            var b = pixels[0];
            if (DataContext is Presentation.Settings.SettingsViewModel vm)
            {
                vm.AccentR = r;
                vm.AccentG = g;
                vm.AccentB = b;
            }
        }
        catch
        {
        }
    }
}
