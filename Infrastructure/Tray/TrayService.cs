using System.Windows;
using System.Windows.Controls;
using Hardcodet.Wpf.TaskbarNotification;

namespace CursorTrail.Infrastructure.Tray;

public sealed class TrayService : IDisposable
{
    private TaskbarIcon? _trayIcon;
    private bool _isDisposed;

    public event EventHandler? ShowSettingsRequested;
    public event EventHandler? ExitRequested;

    public void Initialize()
    {
        if (_trayIcon != null)
            throw new InvalidOperationException("Tray service already initialized");

        Application.Current.Dispatcher.Invoke(() =>
        {
            _trayIcon = new TaskbarIcon
            {
                ToolTipText = "CursorTrail",
                Visibility = Visibility.Visible
            };

            var contextMenu = new ContextMenu();

            var settingsItem = new MenuItem { Header = "Settings" };
            settingsItem.Click += (s, e) => ShowSettingsRequested?.Invoke(this, EventArgs.Empty);
            contextMenu.Items.Add(settingsItem);

            contextMenu.Items.Add(new Separator());

            var exitItem = new MenuItem { Header = "Exit" };
            exitItem.Click += (s, e) => ExitRequested?.Invoke(this, EventArgs.Empty);
            contextMenu.Items.Add(exitItem);

            _trayIcon.ContextMenu = contextMenu;

            _trayIcon.TrayMouseDoubleClick += (s, e) => ShowSettingsRequested?.Invoke(this, EventArgs.Empty);
        });
    }

    public void Show()
    {
        if (_trayIcon != null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _trayIcon.Visibility = Visibility.Visible;
            });
        }
    }

    public void Hide()
    {
        if (_trayIcon != null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _trayIcon.Visibility = Visibility.Collapsed;
            });
        }
    }

    public void ShowBalloon(string title, string message)
    {
        _trayIcon?.ShowBalloonTip(title, message, BalloonIcon.Info);
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        if (_trayIcon != null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _trayIcon.Dispose();
                _trayIcon = null;
            });
        }

        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~TrayService()
    {
        Dispose();
    }
}