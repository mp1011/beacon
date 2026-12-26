namespace Beacon.Core.Models.Level;

/// <summary>
/// The line across a slanted tile: its height at the left and right edges, from 0 (the tile's bottom) to 1 (its top).
/// The members give it in whole pixels down from the tile's top. It changes by at most one pixel per column.
/// </summary>
public readonly record struct Slant(double LeftY, double RightY)
{
    /// <summary>Where the line meets the left edge. Lines of neighbouring tiles join when these are equal.</summary>
    public int LeftEdge => EdgeAt(LeftY);

    /// <summary>Where the line meets the right edge.</summary>
    public int RightEdge => EdgeAt(RightY);

    /// <summary>Where a floor stands in a pixel column (0 is the leftmost): the line, rounded up the screen.</summary>
    public int FloorAt(int column) => (int)Math.Floor(LineAt(column) + Tolerance);

    /// <summary>Where a ceiling ends in a pixel column: the line, rounded down the screen.</summary>
    public int CeilingAt(int column) => (int)Math.Ceiling(LineAt(column) - Tolerance);

    private static int EdgeAt(double height) => (int)Math.Floor((1 - height) * TileMap.TileSize + 0.5);

    /// <summary>Keeps a line meant to be on a whole pixel from landing just beside it.</summary>
    private const double Tolerance = 1e-9;

    private double LineAt(int column) =>
        (1 - (LeftY + (RightY - LeftY) * (column + 0.5) / TileMap.TileSize)) * TileMap.TileSize;
}
