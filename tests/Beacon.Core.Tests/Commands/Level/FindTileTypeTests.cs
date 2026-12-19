namespace Beacon.Core.Tests.Commands.Level;

public class FindTileTypeTests
{
    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly FindTileType _command;

    public FindTileTypeTests()
    {
        var straddling = new int[32, 32];
        straddling[0, 0] = TileSheet.WallTile;
        straddling[31, 31] = TileSheet.WallTile;
        var negative = new int[16, 16];
        negative[15, 15] = TileSheet.WallTile;

        new PlaceTileRegions(_map).Execute([
            new TileRegion(origin: new TileCoordinate(X: 240, Y: 240), tiles: straddling),
            new TileRegion(origin: new TileCoordinate(X: -16, Y: -16), tiles: negative),
        ]);
        _command = _map.TypeFinder();
    }

    private TileType At(int x, int y) => _command.Execute(new TileCoordinate(x, y));

    [Theory]
    [InlineData(240, 240)]
    [InlineData(271, 271)]
    [InlineData(-1, -1)]
    public void ReadsSolidTilesInsideARegion(int x, int y) => Assert.Equal(expected: TileType.Solid, actual: At(x, y));

    [Theory]
    [InlineData(255, 255)]
    [InlineData(256, 256)]
    [InlineData(241, 270)]
    [InlineData(-16, -16)]
    [InlineData(-2, -1)]
    public void ReadsEmptyTilesInsideARegion(int x, int y) => Assert.Equal(expected: TileType.Empty, actual: At(x, y));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(239, 240)]
    [InlineData(272, 256)]
    [InlineData(-17, -1)]
    [InlineData(1_000_000, -1_000_000)]
    [InlineData(int.MinValue, int.MaxValue)]
    public void OutsideEveryRegionIsSolid(int x, int y) => Assert.Equal(expected: TileType.Solid, actual: At(x, y));

    [Fact]
    public void AnEmptyMapIsSolidEverywhere() =>
        Assert.Equal(
            expected: TileType.Solid,
            actual: new TileMap().TypeFinder().Execute(new TileCoordinate(X: 0, Y: 0))
        );

    /// <summary>A second sheet that gives cell 5 the type background, where <c>tiles</c> makes it solid.</summary>
    private static TileSheet BackgroundSheet() => new(
        Name: "back",
        Image: "back.pixels.png",
        Columns: 8,
        Types: new Dictionary<int, TileType> { [5] = TileType.Background }
    );

    [Fact]
    public void ReadsEachTileInTheTypeOfItsOwnSet()
    {
        var map = new TileMap().WithSheet();
        map.Sheets["back"] = BackgroundSheet();
        var tiles = new int[16, 16];
        tiles[1, 1] = 5;
        tiles[2, 1] = TileId.Pack(slot: 1, cell: 5);
        new PlaceTileRegions(map).Execute([
            new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles, sheets: ["tiles", "back"]),
        ]);
        var finder = map.TypeFinder();

        Assert.Equal(expected: TileType.Solid, actual: finder.Execute(new TileCoordinate(X: 1, Y: 1)));
        Assert.Equal(expected: TileType.Background, actual: finder.Execute(new TileCoordinate(X: 2, Y: 1)));
    }
}
