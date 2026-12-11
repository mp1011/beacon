namespace Beacon.Core.Tests.Commands.Level;

public class FindSolidTilesTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly FindSolidTiles _command;

    public FindSolidTilesTests()
    {
        _map.SetSolid(x: 1, y: 1);
        _map.SetSolid(x: -1, y: -1);
        _command = new FindSolidTiles(new FindTileType(_map));
    }

    [Theory]
    [InlineData(16, 16)]
    [InlineData(31, 31)]
    [InlineData(5, 5)]
    public void FindsASolidTileTheRectangleOverlaps(int left, int top) =>
        Assert.Equal(
            expected: [new TileCoordinate(X: 1, Y: 1)],
            actual: _command.Execute(left, top, width: 12, height: 12)
        );

    [Theory]
    [InlineData(4, 16)]
    [InlineData(32, 16)]
    [InlineData(16, 4)]
    [InlineData(16, 32)]
    public void TouchingAnEdgeIsNotOverlapping(int left, int top) =>
        Assert.Empty(_command.Execute(left, top, width: 12, height: 12));

    [Fact]
    public void NegativeCoordinatesAreSupported() =>
        Assert.Equal(
            expected: [new TileCoordinate(X: -1, Y: -1)],
            actual: _command.Execute(left: -8, top: -8, width: 4, height: 4)
        );

    [Theory]
    [InlineData(1_000_000, 1_000_000)]
    [InlineData(-1_000_000, 0)]
    public void FarOutsideEveryRegionIsSolid(int left, int top) =>
        Assert.Equal(expected: 2, actual: _command.Execute(left, top, width: 12, height: 24).Count);
}
