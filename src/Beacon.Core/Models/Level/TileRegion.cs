namespace Beacon.Core.Models.Level;

/// <summary>
/// A dense rectangle of the Main Layer. <see cref="Tiles"/> holds tile numbers (0 is empty), see <see cref="TileId"/>, indexed
/// <c>[x, y]</c> relative to <see cref="Origin"/>. <see cref="Sheets"/> names the <see cref="TileSheet"/>s that the slots
/// of the numbers pick, in order; a sheet no tile uses may be listed.
/// Placed regions never overlap and are <see cref="MinSize"/> to <see cref="MaxSize"/> tiles on each axis
/// (<see cref="Commands.Level.PlaceTileRegions"/> enforces both).
/// </summary>
public sealed class TileRegion
{
    public const int MinSize = 16;
    public const int MaxSize = 256;

    public TileRegion(TileCoordinate origin, int[,] tiles, IReadOnlyList<string> sheets)
    {
        if (sheets.Count is 0 or > TileId.MaxSlots || sheets.Distinct().Count() != sheets.Count)
        {
            throw new ArgumentException(
                message: $"A region lists 1 to {TileId.MaxSlots} different tile sheets.",
                paramName: nameof(sheets)
            );
        }

        Origin = origin;
        Tiles = tiles;
        Sheets = sheets;
    }

    public TileRegion(TileCoordinate origin, int[,] tiles, string sheet = TileSheet.DefaultName)
        : this(origin, tiles, sheets: [sheet])
    {
    }

    /// <summary>The Main Layer coordinate of the upper left tile.</summary>
    public TileCoordinate Origin { get; }

    public int[,] Tiles { get; }

    /// <summary>The names of the <see cref="TileSheet"/>s in <see cref="TileMap.Sheets"/> that the tile slots pick, at least one.</summary>
    public IReadOnlyList<string> Sheets { get; }

    /// <summary>The enemies placed in the region, by world tile, in file order.</summary>
    public IReadOnlyList<EnemySpawn> Enemies { get; init; } = [];

    public int Width => Tiles.GetLength(0);

    public int Height => Tiles.GetLength(1);
}
