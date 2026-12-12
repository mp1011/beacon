namespace Beacon.Core.Tests.Commands.Level;

public class FindTileCellTests
{
    private readonly TileMap _map = new TileMap().WithSheet();

    [Fact]
    public void ReturnsTheRegionsSheetAndTheTileIdOrNullOutside()
    {
        var tiles = new int[16, 16];
        tiles[3, 4] = TileSheet.WallTile;
        new PlaceTileRegions(_map).Execute([new TileRegion(origin: new TileCoordinate(X: 10, Y: 20), tiles)]);
        var command = new FindTileCell(_map);

        Assert.Equal(
            expected: ("tiles", TileSheet.WallTile),
            actual: command.Execute(new TileCoordinate(X: 13, Y: 24))
        );
        Assert.Equal(expected: ("tiles", 0), actual: command.Execute(new TileCoordinate(X: 10, Y: 20)));
        Assert.Null(command.Execute(new TileCoordinate(X: 9, Y: 20)));
    }
}
