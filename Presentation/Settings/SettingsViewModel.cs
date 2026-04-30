using System.ComponentModel;
using System.Windows.Input;
using CursorTrail.Core.Models;
using CursorTrail.Presentation.Commands;
using System.Windows.Media;

namespace CursorTrail.Presentation.Settings;

public sealed class SettingsViewModel : INotifyPropertyChanged
{
    private TrailConfig _config;

    public event PropertyChangedEventHandler? PropertyChanged;

    public SettingsViewModel(TrailConfig config)
    {
        _config = config;
        ApplyCommand = new RelayCommand(_ => OnApply());
        CancelCommand = new RelayCommand(_ => OnCancel());
        SelectColorCommand = new RelayCommand(_ => OnSelectColor());
        SelectPresetCommand = new RelayCommand(p => OnSelectPreset(p as string));
    }


    public byte Opacity
    {
        get => _config.Opacity;
        set
        {
            if (_config.Opacity == value) return;
            _config = _config with { Opacity = value };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Opacity)));
        }
    }

    public int MaxParticles
    {
        get => _config.MaxParticles;
        set
        {
            if (_config.MaxParticles == value) return;
            _config = _config with { MaxParticles = value };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MaxParticles)));
        }
    }

    public float Density
    {
        get => _config.Density;
        set
        {
            if (Math.Abs(_config.Density - value) < 0.001f) return;
            _config = _config with { Density = value };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Density)));
        }
    }

    public EasingType Easing
    {
        get => _config.Easing;
        set
        {
            if (_config.Easing == value) return;
            _config = _config with { Easing = value };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Easing)));
        }
    }

    public CursorTrail.Core.Models.Color AccentColor
    {
        get => _config.AccentColor;
        set
        {
            if (_config.AccentColor == value) return;
            _config = _config with { AccentColor = value };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColorBrush)));
        }
    }

    // Helper properties for XAML two-way binding (sliders can't update fields of a struct directly)
    public int AccentR
    {
        get => _config.AccentColor.R;
        set
        {
            if (_config.AccentColor.R == value) return;
            _config = _config with { AccentColor = new CursorTrail.Core.Models.Color((byte)value, _config.AccentColor.G, _config.AccentColor.B, _config.AccentColor.A) };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentR)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColorBrush)));
        }
    }

    public int AccentG
    {
        get => _config.AccentColor.G;
        set
        {
            if (_config.AccentColor.G == value) return;
            _config = _config with { AccentColor = new CursorTrail.Core.Models.Color(_config.AccentColor.R, (byte)value, _config.AccentColor.B, _config.AccentColor.A) };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentG)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColorBrush)));
        }
    }

    public int AccentB
    {
        get => _config.AccentColor.B;
        set
        {
            if (_config.AccentColor.B == value) return;
            _config = _config with { AccentColor = new CursorTrail.Core.Models.Color(_config.AccentColor.R, _config.AccentColor.G, (byte)value, _config.AccentColor.A) };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentB)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColorBrush)));
        }
    }

    public ICommand ApplyCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand SelectColorCommand { get; }
    public ICommand SelectPresetCommand { get; }

    public Brush AccentColorBrush => new SolidColorBrush(System.Windows.Media.Color.FromArgb(_config.AccentColor.A, _config.AccentColor.R, _config.AccentColor.G, _config.AccentColor.B));

    public TrailConfig ToTrailConfig() => _config;

    private void OnApply()
    {
        // Close dialog with true
        RequestClose?.Invoke(this, true);
    }

    private void OnCancel()
    {
        // Close dialog with false
        RequestClose?.Invoke(this, false);
    }

    private void OnSelectColor()
    {
        // No WinForms dialog anymore - ColorSquare and RGB sliders provide selection in WPF.
    }

    private void OnSelectPreset(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return;
        try
        {
            var h = hex.TrimStart('#');
            var r = Convert.ToByte(h.Substring(0, 2), 16);
            var g = Convert.ToByte(h.Substring(2, 2), 16);
            var b = Convert.ToByte(h.Substring(4, 2), 16);
            _config = _config with { AccentColor = new CursorTrail.Core.Models.Color(r, g, b, 255) };
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentR)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentG)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentB)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColor)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AccentColorBrush)));
        }
        catch
        {
            // ignore invalid
        }
    }

    public event Action<object, bool>? RequestClose;
}
