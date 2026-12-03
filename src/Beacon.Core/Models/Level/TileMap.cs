namespace Beacon.Core.Models.Level;

/// <summary>Sparse tile store for the Main Layer. A coordinate with no entry is empty.</summary>
public sealed class TileMap
{
    /// <summary>Width and height of a tile in pixels.</summary>
    public const int TileSize = 16;

    public Dictionary<TileCoordinate, TileType> Tiles { get; } = [];

    public TileCoordinate Spawn { get; set; }

    public TileCoordinate NpcSpawn { get; set; }
}
