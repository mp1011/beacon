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

    public const int DefaultTileSize = 16;

    /// <summary>Tile sheet mode: the sheet's layout. Null converts the image as one grid.</summary>
    public TileCount? Tiles { get; init; }

    /// <summary>Art pixels per tile side in the output.</summary>
    public int TileSize { get; init; } = DefaultTileSize;

    /// <summary>
    /// A frame of the same character in the same pose, already at the right size: the art pixel size is chosen so the
    /// image's first sprite comes out as tall. Null uses <see cref="PixelSize"/> or detects the grid.
    /// </summary>
    public SizeReference? Match { get; init; }

    /// <summary>Also write the source with the grid drawn over it.</summary>
    public bool Debug { get; init; }
}
