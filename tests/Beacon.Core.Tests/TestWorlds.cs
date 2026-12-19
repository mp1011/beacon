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

    public static ParseWorld Parser(TileMap map, WorldStreaming? world = null)
    {
        var streaming = world ?? new WorldStreaming();
        var place = new PlaceTileRegions(map);
        return new ParseWorld(
            tileMap: map,
            new ReadRegionTileMap(),
            placeTileRegions: place,
            world: streaming,
            new PlaceNearbyRegions(tileMap: map, world: streaming, placeTileRegions: place)
        );
    }
}
