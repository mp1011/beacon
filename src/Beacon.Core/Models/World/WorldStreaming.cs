namespace Beacon.Core.Models.World;

/// <summary>
/// The saved world's decoded regions, which of them are placed on the tile map, and how near the player keeps a region
/// loaded. Distances are in tiles (see <see cref="Commands.World.PlaceNearbyRegions"/>).
/// </summary>
public sealed class WorldStreaming
{
    private const int ScreenWidthInTiles = ScreenLayout.Width / TileMap.TileSize;

    /// <summary>A region this near the player, or nearer, is loaded.</summary>
    public int LoadDistance { get; set; } = ScreenWidthInTiles;

    /// <summary>A loaded region farther from the player than this is unloaded. Greater than <see cref="LoadDistance"/>.</summary>
    public int UnloadDistance { get; set; } = 2 * ScreenWidthInTiles;

    /// <summary>Every region of the world, loaded or not. Empty until a world is parsed.</summary>
    public IReadOnlyList<TileRegion> Regions { get; set; } = [];

    /// <summary>
    /// The list streaming last placed, as the tile map holds it. A tile map holding any other list has a level loaded,
    /// which is not streamed. Null until a world is parsed.
    /// </summary>
    public IReadOnlyList<TileRegion>? Loaded { get; set; }

    /// <summary>Whether the tile map holds the world, rather than a level or nothing.</summary>
    public bool IsPlacedOn(TileMap tileMap) => ReferenceEquals(objA: tileMap.Regions, objB: Loaded);
}
