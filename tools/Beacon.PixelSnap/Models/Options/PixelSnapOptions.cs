namespace Beacon.PixelSnap.Models.Options;

/// <summary>What the caller asked for. Unset optional values mean "detect" or the default.</summary>
public sealed record PixelSnapOptions(string InputPath)
{
    public const double DefaultTolerance = 8;
    public const byte DefaultAlphaThreshold = 128;

    /// <summary>Art pixel size in source pixels; null detects it.</summary>
    public double? PixelSize { get; init; }

    /// <summary>Grid offset in source pixels; null detects it.</summary>
    public double? OffsetX { get; init; }

    public double? OffsetY { get; init; }

    /// <summary>Palette size; null picks the smallest within <see cref="Tolerance"/>, 0 keeps every color.</summary>
    public int? Colors { get; init; }

    /// <summary>Largest RMS color error (0..255 per channel) the automatic palette size accepts.</summary>
    public double Tolerance { get; init; } = DefaultTolerance;

    /// <summary>A source pixel with at least this alpha counts as opaque.</summary>
    public byte AlphaThreshold { get; init; } = DefaultAlphaThreshold;

    /// <summary>Also write the source with the grid drawn over it.</summary>
    public bool Debug { get; init; }
}
