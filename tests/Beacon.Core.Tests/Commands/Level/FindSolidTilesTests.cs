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
    [InlineData(16f, 16f)]
    [InlineData(31.5f, 31.5f)]
    [InlineData(4.5f, 4.5f)]
    public void FindsASolidTileTheRectangleOverlaps(float left, float top) =>
        Assert.Equal([new TileCoordinate(1, 1)], _command.Execute(left, top, 12f, 12f));

    [Theory]
    [InlineData(4f, 16f)]
    [InlineData(32f, 16f)]
    [InlineData(16f, 4f)]
    [InlineData(16f, 32f)]
    public void TouchingAnEdgeIsNotOverlapping(float left, float top) =>
        Assert.Empty(_command.Execute(left, top, 12f, 12f));

    [Fact]
    public void NegativeCoordinatesAreSupported() =>
        Assert.Equal([new TileCoordinate(-1, -1)], _command.Execute(-8f, -8f, 4f, 4f));

    [Theory]
    [InlineData(1_000_000f, 1_000_000f)]
    [InlineData(-1_000_000f, 0f)]
    public void FarOutsideTheMapIsEmpty(float left, float top) =>
        Assert.Empty(_command.Execute(left, top, 12f, 24f));
}
