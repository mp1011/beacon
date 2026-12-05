namespace Beacon.Core.Models.Light;

/// <summary>
/// The Beacon's light over a square window of the Main Layer, traced once when a level starts. Each cell holds the
/// length, in tiles, of the shortest light path from the Beacon's tile centre to that tile's centre. Unreached tiles,
/// and every tile outside the window, hold positive infinity.
/// </summary>
public sealed class LightMap
{
    /// <summary>Path length, in tiles, at which light fades to pure darkness: six 320 px screen widths.</summary>
    public const int FalloffRadius = 6 * Camera.ViewWidth / TileMap.TileSize;

    /// <summary>The tile at index 0 of <see cref="PathLengths"/>, the window's top-left.</summary>
    public TileCoordinate Origin { get; set; }

    /// <summary>Width and height of the window in tiles.</summary>
    public int Size { get; set; }

    /// <summary>Row-major path lengths in tiles, <see cref="Size"/> by <see cref="Size"/>.</summary>
    public float[] PathLengths { get; set; } = [];

    /// <summary>The path length at a tile, or positive infinity outside the window.</summary>
    public float PathLengthAt(TileCoordinate tile)
    {
        var x = tile.X - Origin.X;
        var y = tile.Y - Origin.Y;
        return x < 0 || y < 0 || x >= Size || y >= Size ? float.PositiveInfinity : PathLengths[y * Size + x];
    }
}
