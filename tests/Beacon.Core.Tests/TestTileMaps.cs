namespace Beacon.Core.Tests;

/// <summary>Builds tile maps for tests. Outside every region is solid, so open space must be placed explicitly.</summary>
internal static class TestTileMaps
{
    /// <summary>
    /// A map whose regions are empty over a rectangle, by default the 400x400 tiles from (-200,-200): wider than the
    /// Beacon's light reaches from near the origin.
    /// </summary>
    public static TileMap Open(int left = -200, int top = -200, int width = 400, int height = 400)
    {
        var map = new TileMap();
        var regions = new SplitIntoTileRegions().Execute(new TileType[width, height])
            .Select(r => new TileRegion(origin: new TileCoordinate(X: r.Origin.X + left, Y: r.Origin.Y + top), r.Tiles))
            .ToArray();
        new PlaceTileRegions(map).Execute(regions);
        return map;
    }

    /// <summary>Sets a tile inside one of the map's regions.</summary>
    public static void Set(this TileMap map, int x, int y, TileType type)
    {
        var region = map.Regions.Single(r =>
            x >= r.Origin.X && y >= r.Origin.Y && x - r.Origin.X < r.Width && y - r.Origin.Y < r.Height);
        region.Tiles[x - region.Origin.X, y - region.Origin.Y] = type;
    }

    public static void SetSolid(this TileMap map, int x, int y) => map.Set(x, y, TileType.Solid);

    /// <summary>The solid tiles in the rectangle from (0,0) of the given size, ordered by X then Y.</summary>
    public static IReadOnlyList<TileCoordinate> SolidsWithin(this TileMap map, int width, int height)
    {
        var find = new FindTileType(map);
        var found = new List<TileCoordinate>();
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                if (find.Execute(new TileCoordinate(x, y)) == TileType.Solid)
                {
                    found.Add(new TileCoordinate(x, y));
                }
            }
        }

        return found;
    }

    public static ParseLevelMap TextParser(TileMap map) => new(
        tileMap: map,
        new SplitIntoTileRegions(),
        new PlaceTileRegions(map)
    );

    public static ParseBitmapLevelMap BitmapParser(TileMap map) =>
        new(tileMap: map, new SplitIntoTileRegions(), new PlaceTileRegions(map));
}
