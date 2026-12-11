namespace Beacon.Core.Tests.Commands.Level;

public class FindTileTypeTests
{
    private readonly TileMap _map = new();
    private readonly FindTileType _command;

    public FindTileTypeTests()
    {
        var straddling = new TileType[32, 32];
        straddling[0, 0] = TileType.Solid;
        straddling[31, 31] = TileType.Solid;
        var negative = new TileType[16, 16];
        negative[15, 15] = TileType.Solid;

        new PlaceTileRegions(_map).Execute([
            new TileRegion(origin: new TileCoordinate(X: 240, Y: 240), tiles: straddling),
            new TileRegion(origin: new TileCoordinate(X: -16, Y: -16), tiles: negative),
        ]);
        _command = new FindTileType(_map);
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
            actual: new FindTileType(new TileMap()).Execute(new TileCoordinate(X: 0, Y: 0))
        );
}
