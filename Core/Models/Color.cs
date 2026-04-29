using System.Text.Json;
using System.Text.Json.Serialization;

namespace CursorTrail.Core.Models;

public readonly struct Color : IEquatable<Color>
{
    public byte R { get; }
    public byte G { get; }
    public byte B { get; }
    public byte A { get; }

    public Color(byte r, byte g, byte b, byte a = 255)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    public uint Argb => (uint)((A << 24) | (R << 16) | (G << 8) | B);

    public static Color FromArgb(uint argb) => new(
        (byte)((argb >> 16) & 0xFF),
        (byte)((argb >> 8) & 0xFF),
        (byte)(argb & 0xFF),
        (byte)((argb >> 24) & 0xFF));

    public static Color FromRgb(byte r, byte g, byte b) => new(r, g, b, 255);

    public string ToHex() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";

    public static Color Parse(string hex)
    {
        if (string.IsNullOrEmpty(hex) || hex.Length < 7)
            throw new ArgumentException("Invalid hex color format", nameof(hex));

        hex = hex.TrimStart('#');
        if (hex.Length == 6)
        {
            return new Color(
                Convert.ToByte(hex[..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16));
        }
        else if (hex.Length == 8)
        {
            return new Color(
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16),
                Convert.ToByte(hex[6..8], 16),
                Convert.ToByte(hex[..2], 16));
        }

        throw new ArgumentException("Invalid hex color format", nameof(hex));
    }

    public bool Equals(Color other) => Argb == other.Argb;
    public override bool Equals(object? obj) => obj is Color other && Equals(other);
    public override int GetHashCode() => (int)Argb;
    public static bool operator ==(Color left, Color right) => left.Equals(right);
    public static bool operator !=(Color left, Color right) => !left.Equals(right);
    public override string ToString() => ToHex();
}

public class ColorJsonConverter : JsonConverter<Color>
{
    public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("Expected string color value");

        var value = reader.GetString();
        return Color.Parse(value ?? "#000000");
    }

    public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToHex());
    }
}