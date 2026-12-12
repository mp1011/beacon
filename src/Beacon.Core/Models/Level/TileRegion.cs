namespace Beacon.Core.Models.Level;

/// <summary>
/// A dense rectangle of the Main Layer. <see cref="Tiles"/> holds tile ids (0 is empty, 1 is the sheet's first cell),
/// indexed <c>[x, y]</c> relative to <see cref="Origin"/>, and <see cref="Sheet"/> names the <see cref="TileSheet"/> they index.
/// Placed regions never overlap and are <see cref="MinSize"/> to <see cref="MaxSize"/> tiles on each axis
/// (<see cref="Commands.Level.PlaceTileRegions"/> enforces both).
/// </summary>
public sealed class TileRegion(TileCoordinate origin, int[,] tiles, string sheet = TileSheet.DefaultName)
{
    public const int MinSize = 16;
    public const int MaxSize = 256;

    /// <summary>The Main Layer coordinate of the upper left tile.</summary>
    public TileCoordinate Origin { get; } = origin;

    public int[,] Tiles { get; } = tiles;

    /// <summary>The name of the <see cref="TileSheet"/> in <see cref="TileMap.Sheets"/> that gives the ids meaning.</summary>
    public string Sheet { get; } = sheet;

    public int Width => Tiles.GetLength(0);

    public int Height => Tiles.GetLength(1);
}
