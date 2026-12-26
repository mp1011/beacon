namespace Beacon.Core.Commands.World;

/// <summary>
/// Replaces the tile map with the world the World Map Editor saved: the tiles of the regions near the spawn (every region
/// is kept in <see cref="WorldStreaming"/>), the player's spawn on the first Beacon, and every Beacon with only that first
/// one active, and the enemies of every region, loaded or not. The world has no tile layers. The
/// <see cref="EnemyTypeRegistry"/> must be filled. Throws <see cref="FormatException"/> for no Beacons, or for a region
/// whose file is missing, broken, does not cover the region's bounds or holds an enemy of an unknown type, or for a slanted tile whose line breaks off (<see cref="IsSlantBroken"/>), and <see cref="ArgumentException"/> for tiles <see cref="PlaceTileRegions"/> refuses. The map is
/// unchanged when it throws.
/// </summary>
[ExceedsDependencyLimit("Reads the regions, checks them, then hands them to streaming to place those near the spawn.")]
public sealed class ParseWorld(
    TileMap tileMap,
    ReadRegionTileMap readRegionTileMap,
    PlaceTileRegions placeTileRegions,
    WorldStreaming world,
    EnemyTypeRegistry enemyTypes,
    PlaceNearbyRegions placeNearbyRegions,
    FindBrokenSlants findBrokenSlants)
{
    /// <param name="regionFiles">The bytes of each region's <c>.region</c> file, by region name.</param>
    /// <param name="beacons">The Beacons' tiles, in the order of <c>beacons.json</c>.</param>
    public void Execute(
        IReadOnlyList<WorldRegion> regions,
        IReadOnlyDictionary<string, byte[]> regionFiles,
        IReadOnlyList<TileCoordinate> beacons)
    {
        if (beacons.Count == 0)
        {
            throw new FormatException("beacons.json holds no Beacons, and the player starts at the first one.");
        }

        var all = regions.Select(region => Read(region, regionFiles)).ToList();

        // Placing them all first refuses a bad region now, not when the player nears it.
        var previous = tileMap.Regions;
        placeTileRegions.Execute(all);
        if (findBrokenSlants.Execute() is [var first, ..] broken)
        {
            placeTileRegions.Execute(previous);
            throw new FormatException(
                $"The slanted tile at ({first.X}, {first.Y}) breaks off partway up a side ({broken.Count} such in all). " +
                "Put a slant at the same height beside it."
            );
        }

        // Then from nothing loaded, so only the regions near the spawn are.
        placeTileRegions.Execute([]);
        world.Regions = all;
        world.Loaded = tileMap.Regions;
        placeNearbyRegions.Execute(beacons[0]);

        tileMap.Spawn = beacons[0];
        tileMap.Beacons = beacons.Select((tile, index) => new LevelBeacon(tile, active: index == 0)).ToList();
        tileMap.EnemySpawns = all.SelectMany(region => region.Enemies).ToList();
        tileMap.Layers = [];
    }

    private bool IsKnown(string type) => enemyTypes.Types.Any(known => known.Name == type);

    private TileRegion Read(WorldRegion region, IReadOnlyDictionary<string, byte[]> regionFiles)
    {
        var file = region.Name + ".region";
        if (!regionFiles.TryGetValue(key: region.Name, value: out var bytes))
        {
            throw new FormatException($"{file} is missing.");
        }

        TileRegion tiles;
        try
        {
            tiles = readRegionTileMap.Execute(bytes);
            if (tiles.Enemies.FirstOrDefault(enemy => !IsKnown(enemy.Type)) is { } unknown)
            {
                throw new FormatException($"It holds an enemy of type '{unknown.Type}', which enemies.json does not have.");
            }
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{file} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }

        var covered = new Rectangle(x: tiles.Origin.X, y: tiles.Origin.Y, width: tiles.Width, height: tiles.Height);
        return covered == region.Bounds
            ? tiles
            : throw new FormatException($"{file} does not cover the bounds regions.json gives '{region.Name}'.");
    }
}
