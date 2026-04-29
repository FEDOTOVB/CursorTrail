using System.Threading.Channels;
using CursorTrail.Core.Interfaces;
using CursorTrail.Core.Models;
using CursorTrail.Core.Utils;

namespace CursorTrail.Infrastructure.Settings;

public sealed class SettingsService : ISettingsService
{
    private readonly string _path;
    private AppSettings _cached;
    private readonly Channel<AppSettings> _writeQueue;
    private readonly CancellationTokenSource _cts;
    private bool _isDisposed;

    public AppSettings Current => _cached;

    public event EventHandler<SettingsChangedEventArgs>? Changed;

    public SettingsService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var directory = Path.Combine(appData, "CursorTrail");
        _path = Path.Combine(directory, "settings.json");
        _cached = AppSettings.Default;
        _writeQueue = Channel.CreateBounded<AppSettings>(1);
        _cts = new CancellationTokenSource();
        StartWriter();
    }

    public SettingsService(string customPath)
    {
        _path = customPath;
        _cached = AppSettings.Default;
        _writeQueue = Channel.CreateBounded<AppSettings>(1);
        _cts = new CancellationTokenSource();
        StartWriter();
    }

    private void StartWriter()
    {
        Task.Run(async () =>
        {
            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    var settings = await _writeQueue.Reader.ReadAsync(_cts.Token).ConfigureAwait(false);
                    try
                    {
                        JsonHelper.ToFile(_path, settings);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to save settings: {ex.Message}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
        }, _cts.Token);
    }

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var settings = await JsonHelper.FromFileAsync<AppSettings>(_path, cancellationToken).ConfigureAwait(false);
            _cached = settings;
            return settings;
        }
        catch (FileNotFoundException)
        {
            _cached = AppSettings.Default;
            return _cached;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load settings: {ex.Message}");
            _cached = AppSettings.Default;
            return _cached;
        }
    }

    public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        if (settings is null)
            throw new ArgumentNullException(nameof(settings));

        var oldSettings = _cached;
        _cached = settings;

        Changed?.Invoke(this, new SettingsChangedEventArgs(oldSettings, settings));

        if (!_writeQueue.Writer.TryWrite(settings))
        {
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _cts.Cancel();
        _writeQueue.Writer.Complete();
        _cts.Dispose();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    ~SettingsService()
    {
        Dispose();
    }
}