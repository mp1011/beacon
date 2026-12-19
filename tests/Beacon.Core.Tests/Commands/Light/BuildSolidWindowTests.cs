namespace Beacon.Core.Tests.Commands.Light;

public class BuildSolidWindowTests
{
    private readonly TileMap _map = new TileMap().WithSheet();

    private static TileRegion Region(int x, int y, params (int X, int Y)[] walls)
    {
        var tiles = new int[20, 20];
        foreach (var (wallX, wallY) in walls)
        {
            tiles[wallX, wallY] = TileSheet.WallTile;
        }

        return new TileRegion(origin: new TileCoordinate(x, y), tiles);
    }

    [Theory]
    [InlineData(-30, -30, 100)]
    [InlineData(10, 5, 40)]
    [InlineData(-5, -5, 12)]
    [InlineData(200, 200, 8)]
    public void EachCellIsSolidWhereTheTileLookupSaysItIs(int originX, int originY, int size)
    {
        // Two regions with void between them.
        TileRegion[] regions = [Region(x: 0, y: 0, (0, 0), (15, 7), (19, 19)), Region(x: 30, y: 3, (0, 4), (11, 2))];
        new PlaceTileRegions(_map).Execute(regions);
        var find = _map.TypeFinder();

        var solid = new BuildSolidWindow(_map).Execute(regions, origin: new TileCoordinate(originX, originY), size);

        Assert.Equal(expected: size * size, actual: solid.Length);
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var tile = new TileCoordinate(X: originX + x, Y: originY + y);
                Assert.Equal(expected: find.Execute(tile) == TileType.Solid, actual: solid[y * size + x]);
            }
        }
    }

    [Fact]
    public void AWindowDoesNotBlockLight()
    {
        var region = Region(x: 0, y: 0);
        region.Tiles[0, 0] = TestTileMaps.WindowTile;

        var solid = new BuildSolidWindow(_map).Execute(
            regions: [region],
            origin: new TileCoordinate(X: 0, Y: 0),
            size: 1
        );

        Assert.Equal(expected: [false], actual: solid);
    }

    [Fact]
    public void ReadsTheRegionsItIsGivenWhetherOrNotTheyArePlaced()
    {
        var solid = new BuildSolidWindow(_map).Execute(
            regions: [Region(x: 0, y: 0, (1, 0))],
            origin: new TileCoordinate(X: 0, Y: 0),
            size: 2
        );

        Assert.Equal(expected: [false, true, false, false], actual: solid);
    }

    [Fact]
    public void ASheetThatIsListedButNotLoadedIsFineWhileNoTileUsesIt()
    {
        var tiles = new int[20, 20];
        tiles[2, 2] = TileSheet.WallTile;
        tiles[3, 2] = TileId.Pack(slot: 0, cell: 0);
        var region = new TileRegion(
            origin: new TileCoordinate(X: 0, Y: 0),
            tiles,
            sheets: ["tiles", "unloaded"]
        );

        var solid = new BuildSolidWindow(_map).Execute(
            regions: [region],
            origin: new TileCoordinate(X: 0, Y: 0),
            size: 20
        );

        Assert.True(solid[2 * 20 + 2]);
        Assert.False(solid[2 * 20 + 3]);
    }

    /// <summary>A second sheet that gives cell 5 the type background, where <c>tiles</c> makes it solid.</summary>
    private static TileSheet BackgroundSheet() => new(
        Name: "back",
        Image: "back.pixels.png",
        Columns: 8,
        Types: new Dictionary<int, TileType> { [5] = TileType.Background }
    );

    [Fact]
    public void BlocksLightAtTheSolidTileOfASetOnly()
    {
        _map.Sheets["back"] = BackgroundSheet();
        var tiles = new int[20, 20];
        tiles[1, 1] = 5;
        tiles[2, 1] = TileId.Pack(slot: 1, cell: 5);
        var region = new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles, sheets: ["tiles", "back"]);

        var solid = new BuildSolidWindow(_map).Execute(
            regions: [region],
            origin: new TileCoordinate(X: 0, Y: 0),
            size: 20
        );

        Assert.True(solid[1 * 20 + 1]);
        Assert.False(solid[1 * 20 + 2]);
    }
}
