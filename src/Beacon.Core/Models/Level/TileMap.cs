namespace Beacon.Core.Models.Level;

/// <summary>
/// The Main Layer: non-overlapping <see cref="TileRegion"/>s. A coordinate outside every region is solid. Only
/// <see cref="Commands.Level.PlaceTileRegions"/> changes the regions; read tiles through
/// <see cref="Commands.Level.FindTileType"/>.
/// </summary>
public sealed class TileMap
{
    /// <summary>Width and height of a tile in pixels.</summary>
    public const int TileSize = 16;

    /// <summary>log2 of the width and height in tiles of a <see cref="RegionsByCell"/> cell: 256, the largest region.</summary>
    public const int CellShift = 8;

    public IReadOnlyList<TileRegion> Regions { get; set; } = [];

    /// <summary>
    /// The regions overlapping each cell of 256x256 tiles, keyed by <c>(x &gt;&gt; CellShift, y &gt;&gt; CellShift)</c>.
    /// A region spans at most two cells per axis.
    /// </summary>
    public Dictionary<TileCoordinate, List<TileRegion>> RegionsByCell { get; } = [];

    public TileCoordinate Spawn { get; set; }

    public TileCoordinate NpcSpawn { get; set; }

    /// <summary>The tile holding the level's one Beacon; (0,0) when the level marks none.</summary>
    public TileCoordinate BeaconTile { get; set; }
}
