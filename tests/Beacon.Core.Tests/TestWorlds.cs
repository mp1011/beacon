namespace Beacon.Core.Tests;

/// <summary>Builds the pieces of a saved world, as the World Map Editor writes them.</summary>
internal static class TestWorlds
{
    public static WorldRegion Region(string name, int x, int y, int width = 20, int height = 20) =>
        new(Name: name, Bounds: new Rectangle(x, y, width, height));

    /// <summary>The bytes of a region file, empty but for the given world tiles.</summary>
    public static byte[] File(WorldRegion region, params TileCoordinate[] solid) => new WriteRegionTileMap().Execute(
        region.Bounds,
        sheets: [TileSheet.DefaultName],
        tileAt: (x, y) => solid.Contains(new TileCoordinate(x, y)) ? TileSheet.WallTile : 0
    );

    /// <summary>The bytes of a region file with the given world tiles solid and the given enemies.</summary>
    public static byte[] FileWithEnemies(
        WorldRegion region,
        IReadOnlyCollection<TileCoordinate> solid,
        params EnemySpawn[] enemies) => new WriteRegionTileMap().Execute(
        region.Bounds,
        sheets: [TileSheet.DefaultName],
        tileAt: (x, y) => solid.Contains(new TileCoordinate(x, y)) ? TileSheet.WallTile : 0,
        enemies: enemies
    );

    public static ParseWorld Parser(TileMap map, WorldStreaming? world = null)
    {
        var streaming = world ?? new WorldStreaming();
        var place = new PlaceTileRegions(map);
        return new ParseWorld(
            tileMap: map,
            new ReadRegionTileMap(),
            placeTileRegions: place,
            world: streaming,
            enemyTypes: TestEnemyTypes.Registry(),
            new PlaceNearbyRegions(tileMap: map, world: streaming, placeTileRegions: place),
            new FindBrokenSlants(tileMap: map, findTileShape: map.ShapeFinder(), isSlantBroken: new IsSlantBroken())
        );
    }
}
