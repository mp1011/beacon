namespace Beacon.Core.Models.Light;

/// <summary>One Beacon's light over a square window of the Main Layer (see <see cref="LightMap"/>).</summary>
public sealed class LightWindow(TileCoordinate origin, int size)
{
    /// <summary>The tile at index 0 of <see cref="PathLengths"/>, the window's top-left.</summary>
    public TileCoordinate Origin { get; } = origin;

    /// <summary>Width and height of the window in tiles.</summary>
    public int Size { get; } = size;

    /// <summary>Row-major path lengths in tiles, <see cref="Size"/> by <see cref="Size"/>; all positive infinity at first.</summary>
    public float[] PathLengths { get; } = NewPathLengths(size);

    /// <summary>The path length at a tile, or positive infinity outside the window.</summary>
    public float PathLengthAt(TileCoordinate tile)
    {
        var x = tile.X - Origin.X;
        var y = tile.Y - Origin.Y;
        return x < 0 || y < 0 || x >= Size || y >= Size ? float.PositiveInfinity : PathLengths[y * Size + x];
    }

    private static float[] NewPathLengths(int size)
    {
        var lengths = new float[size * size];
        Array.Fill(array: lengths, value: float.PositiveInfinity);
        return lengths;
    }
}
