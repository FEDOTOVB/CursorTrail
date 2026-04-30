using System.Windows;
using System.Windows.Interop;
using CursorTrail.Infrastructure.Tray;
using CursorTrail.Infrastructure.Settings;
using CursorTrail.Infrastructure.Hotkeys;
using CursorTrail.Infrastructure.Hooks;
using CursorTrail.Rendering.Overlay;
using ToggleEventArgs = CursorTrail.Infrastructure.Hotkeys.ToggleEventArgs;

namespace CursorTrail.App;

public partial class App : Application
{
    private TrayService? _trayService;
    private SettingsService? _settingsService;
    private GlobalHotkeyManager? _hotkeyManager;
    private LowLevelMouseHook? _mouseHook;
    private Window? _hiddenWindow;
    private OverlayWindow? _overlayWindow;
    private bool _isTrailEnabled = true;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _hiddenWindow = new Window
        {
            Width = 0,
            Height = 0,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Visibility = Visibility.Hidden
        };
        _hiddenWindow.Show();

        var handle = new WindowInteropHelper(_hiddenWindow).Handle;

        _settingsService = new SettingsService();
        _trayService = new TrayService();
        _hotkeyManager = new GlobalHotkeyManager();
        _mouseHook = new LowLevelMouseHook();

        _overlayWindow = new OverlayWindow();
        _overlayWindow.Show();

        _trayService.ShowSettingsRequested += OnShowSettings;
        _trayService.ExitRequested += OnExit;

        _trayService.Initialize();
        _trayService.ShowBalloon("CursorTrail", "Started! Press Ctrl+Shift+T to toggle trail.");

        _mouseHook.PositionChanged += OnMouseMove;
        _mouseHook.Start();

        _hotkeyManager.Initialize(handle);
        _hotkeyManager.Toggled += OnHotkeyToggle;
    }

    private void OnMouseMove(object? sender, Core.Models.Point e)
    {
        var pos = LowLevelMouseHook.GetCurrentPosition();
        _overlayWindow?.UpdateCursorPosition(pos);
    }

    private void OnHotkeyToggle(object? sender, ToggleEventArgs e)
    {
        _isTrailEnabled = !_isTrailEnabled;
        _overlayWindow?.SetEnabled(_isTrailEnabled);
        _trayService?.ShowBalloon("CursorTrail", $"Trail: {(_isTrailEnabled ? "ON" : "OFF")}");
    }

    private void OnShowSettings(object? sender, EventArgs e)
    {
        try
        {
            var settings = _settingsService?.Current ?? Core.Models.AppSettings.Default;

            var window = new Presentation.Settings.SettingsWindow();
            var vm = new Presentation.Settings.SettingsViewModel(settings.Trail);
            window.DataContext = vm;

            // Keep the overlay visible and apply live preview while editing settings
            void VmOnPropertyChanged(object? s, System.ComponentModel.PropertyChangedEventArgs args)
            {
                var live = vm.ToTrailConfig();
                _overlayWindow?.ApplyConfig(live);
            }

            vm.PropertyChanged += VmOnPropertyChanged;
            try
            {
                var result = window.ShowDialog();
                if (result == true)
                {
                    var newTrail = vm.ToTrailConfig();
                    var newSettings = new Core.Models.AppSettings(newTrail, settings.Hotkey);
                    _settingsService?.SaveAsync(newSettings);
                    _overlayWindow?.ApplyConfig(newTrail);
                }
            }
            finally
            {
                vm.PropertyChanged -= VmOnPropertyChanged;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to open settings window: {ex}");
        }
    }

    private void OnExit(object? sender, EventArgs e)
    {
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _overlayWindow?.Dispose();
        _mouseHook?.Dispose();
        _hotkeyManager?.Dispose();
        _trayService?.Dispose();
        _settingsService?.Dispose();
        _hiddenWindow?.Close();

        base.OnExit(e);
    }
}