namespace Beacon.Core.Models.Level;

/// <summary>
/// A dense rectangle of the Main Layer. <see cref="Tiles"/> is indexed <c>[x, y]</c> relative to <see cref="Origin"/>.
/// Placed regions never overlap and are <see cref="MinSize"/> to <see cref="MaxSize"/> tiles on each axis
/// (<see cref="Commands.Level.PlaceTileRegions"/> enforces both).
/// </summary>
public sealed class TileRegion(TileCoordinate origin, TileType[,] tiles)
{
    public const int MinSize = 16;
    public const int MaxSize = 256;

    /// <summary>The Main Layer coordinate of the upper left tile.</summary>
    public TileCoordinate Origin { get; } = origin;

    public TileType[,] Tiles { get; } = tiles;

    public int Width => Tiles.GetLength(0);

    public int Height => Tiles.GetLength(1);
}
