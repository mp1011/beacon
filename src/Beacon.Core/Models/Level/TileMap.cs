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

    /// <summary>The tile coordinate a world pixel is in, on either axis.</summary>
    public static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileSize);

    /// <summary>log2 of the width and height in tiles of a <see cref="RegionsByCell"/> cell: 256, the largest region.</summary>
    public const int CellShift = 8;

    public IReadOnlyList<TileRegion> Regions { get; set; } = [];

    /// <summary>
    /// The regions overlapping each cell of 256x256 tiles, keyed by <c>(x &gt;&gt; CellShift, y &gt;&gt; CellShift)</c>.
    /// A region spans at most two cells per axis.
    /// </summary>
    public Dictionary<TileCoordinate, List<TileRegion>> RegionsByCell { get; } = [];

    /// <summary>The tile sheets by name; every <see cref="TileRegion.Sheet"/> names one.</summary>
    public Dictionary<string, TileSheet> Sheets { get; } = [];

    /// <summary>The level's decorative layers, back to front.</summary>
    public IReadOnlyList<TileLayer> Layers { get; set; } = [];

    /// <summary>Whether any layer is drawn behind the Main Layer, so its empty tiles must stay see-through.</summary>
    public bool HasLayersBehind => Layers.Any(layer => layer.Order < 0);

    public TileCoordinate Spawn { get; set; }

    /// <summary>One spawn per enemy marker in the level, in reading order, each naming its enemy type; empty when it has none.</summary>
    public IReadOnlyList<EnemySpawn> EnemySpawns { get; set; } = [];

    /// <summary>The level's Beacons, active or not; empty when the level marks none, and then the level is dark.</summary>
    public IReadOnlyList<LevelBeacon> Beacons { get; set; } = [];
}
