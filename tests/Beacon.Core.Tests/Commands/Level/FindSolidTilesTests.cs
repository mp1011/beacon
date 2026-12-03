using Beacon.Core.Commands.Level;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Level;

public class FindSolidTilesTests
{
    private readonly TileMap _map = new();
    private readonly FindSolidTiles _command;

    public FindSolidTilesTests()
    {
        _map.Tiles[new TileCoordinate(1, 1)] = TileType.Solid;
        _map.Tiles[new TileCoordinate(-1, -1)] = TileType.Solid;
        _map.Tiles[new TileCoordinate(2, 2)] = TileType.Empty;
        _command = new FindSolidTiles(_map);
    }

    [Theory]
    [InlineData(16, 16)]
    [InlineData(31, 31)]
    [InlineData(5, 5)]
    public void FindsASolidTileTheRectangleOverlaps(int left, int top) =>
        Assert.Equal([new TileCoordinate(1, 1)], _command.Execute(left, top, 12, 12));

    [Theory]
    [InlineData(4, 16)]
    [InlineData(32, 16)]
    [InlineData(16, 4)]
    [InlineData(16, 32)]
    public void TouchingAnEdgeIsNotOverlapping(int left, int top) =>
        Assert.Empty(_command.Execute(left, top, 12, 12));

    [Fact]
    public void NegativeCoordinatesAreSupported() =>
        Assert.Equal([new TileCoordinate(-1, -1)], _command.Execute(-8, -8, 4, 4));

    [Theory]
    [InlineData(1_000_000, 1_000_000)]
    [InlineData(-1_000_000, 0)]
    public void FarOutsideTheMapIsEmpty(int left, int top) =>
        Assert.Empty(_command.Execute(left, top, 12, 24));
}
