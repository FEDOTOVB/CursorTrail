using System.Text.Json;
using System.Text.Json.Serialization;
using CursorTrail.Core.Models;

namespace CursorTrail.Core.Utils;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new ColorJsonConverter() }
    };

    public static JsonSerializerOptions Options => _options;

    public static async Task<T> FromFileAsync<T>(string path, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        if (!File.Exists(path))
            throw new FileNotFoundException("Settings file not found", path);

        var json = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
        return JsonSerializer.Deserialize<T>(json, _options) 
            ?? throw new JsonException("Failed to deserialize JSON");
    }

    public static async Task ToFileAsync<T>(string path, T data, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(data, _options);
        await File.WriteAllTextAsync(path, json, cancellationToken).ConfigureAwait(false);
    }

    public static T FromFile<T>(string path)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        if (!File.Exists(path))
            throw new FileNotFoundException("Settings file not found", path);

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, _options) 
            ?? throw new JsonException("Failed to deserialize JSON");
    }

    public static void ToFile<T>(string path, T data)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(path, json);
    }
}