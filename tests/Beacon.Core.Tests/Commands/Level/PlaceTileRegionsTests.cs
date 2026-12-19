namespace Beacon.Core.Tests.Commands.Level;

public class PlaceTileRegionsTests
{
    private readonly TileMap _map = new TileMap().WithSheet();

    private static TileRegion Region(int left, int top, int width = 16, int height = 16) =>
        new(origin: new TileCoordinate(X: left, Y: top), tiles: new int[width, height]);

    private void Place(params TileRegion[] regions) => new PlaceTileRegions(_map).Execute(regions);

    [Fact]
    public void RejectsATileIdItsSheetDoesNotDescribeAndLeavesTheMapUnchanged()
    {
        var tiles = new int[16, 16];
        tiles[5, 5] = 65;

        Assert.Throws<ArgumentException>(() => Place(new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles)));
        Assert.Empty(_map.Regions);
    }

    [Fact]
    public void RejectsATileOfASheetThatIsNotLoaded()
    {
        var tiles = new int[16, 16];
        tiles[1, 1] = 1;

        Assert.Throws<ArgumentException>(() => Place(
            new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles, sheet: "missing")
        ));
    }

    [Fact]
    public void AcceptsAListedSheetThatNoTileUsesEvenWhenItIsNotLoaded()
    {
        var tiles = new int[16, 16];
        tiles[1, 1] = TileSheet.WallTile;

        Place(new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles, sheets: ["tiles", "unused"]));

        Assert.Single(_map.Regions);
    }

    [Fact]
    public void RejectsATileWhoseSlotIsPastTheList()
    {
        var tiles = new int[16, 16];
        tiles[1, 1] = TileId.Pack(slot: 1, cell: 1);

        Assert.Throws<ArgumentException>(() => Place(new TileRegion(origin: new TileCoordinate(X: 0, Y: 0), tiles)));
    }

    [Theory]
    [InlineData(15, 16)]
    [InlineData(16, 15)]
    [InlineData(257, 16)]
    [InlineData(16, 257)]
    public void RejectsARegionOutsideTheSizeLimits(int width, int height) =>
        Assert.Throws<ArgumentException>(() => Place(Region(left: 0, top: 0, width, height)));

    [Theory]
    [InlineData(16, 16)]
    [InlineData(256, 256)]
    [InlineData(16, 256)]
    public void AcceptsARegionAtTheSizeLimits(int width, int height)
    {
        var region = Region(left: 0, top: 0, width, height);

        Place(region);

        Assert.Equal(expected: [region], actual: _map.Regions);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(-15, -15)]
    [InlineData(15, 0)]
    [InlineData(0, -15)]
    public void RejectsOverlappingRegions(int left, int top) =>
        Assert.Throws<ArgumentException>(() => Place(Region(left: 0, top: 0), Region(left, top)));

    [Fact]
    public void RejectsOverlapAcrossACellBoundary() =>
        Assert.Throws<ArgumentException>(() => Place(
            Region(left: 250, top: 250, width: 20, height: 20),
            Region(left: 260, top: 20, width: 20, height: 256)
        ));

    [Fact]
    public void RejectsARegionRunningPastTheIntegerRange() =>
        Assert.Throws<ArgumentException>(() => Place(Region(left: int.MaxValue - 10, top: 0)));

    [Fact]
    public void AcceptsARegionEndingAtTheIntegerRange()
    {
        Place(Region(left: int.MaxValue - 15, top: int.MaxValue - 15), Region(left: int.MinValue, top: int.MinValue));

        Assert.Equal(expected: 2, actual: _map.Regions.Count);
    }

    [Fact]
    public void AcceptsTouchingRegions()
    {
        Place(Region(left: 0, top: 0), Region(left: 16, top: 0), Region(left: 0, top: 16), Region(left: -16, top: -16));

        Assert.Equal(expected: 4, actual: _map.Regions.Count);
    }

    [Fact]
    public void PlacingAgainReplacesThePreviousRegions()
    {
        var second = Region(left: 0, top: 0);

        Place(Region(left: 0, top: 0), Region(left: 16, top: 0));
        Place(second);

        Assert.Equal(expected: [second], actual: _map.Regions);
        Assert.All(
            collection: _map.RegionsByCell.Values,
            action: cell => Assert.Equal(expected: [second], actual: cell)
        );
    }

    [Fact]
    public void ARejectedPlacementLeavesTheMapUnchanged()
    {
        var first = Region(left: 0, top: 0);
        Place(first);

        Assert.Throws<ArgumentException>(() => Place(Region(left: 100, top: 100), Region(left: 105, top: 105)));

        Assert.Equal(expected: [first], actual: _map.Regions);
        Assert.Equal(expected: TileType.Empty, actual: _map.TypeFinder().Execute(new TileCoordinate(X: 0, Y: 0)));
        Assert.Equal(
            expected: TileType.Solid,
            actual: _map.TypeFinder().Execute(new TileCoordinate(X: 100, Y: 100))
        );
    }

    [Fact]
    public void IndexesARegionUnderEveryCellItOverlaps()
    {
        var region = Region(left: -8, top: 250, width: 16, height: 16);

        Place(region);

        Assert.Equal(
            expected: [
                new TileCoordinate(X: -1, Y: 0),
                new TileCoordinate(X: -1, Y: 1),
                new TileCoordinate(X: 0, Y: 0),
                new TileCoordinate(X: 0, Y: 1)
            ],
            actual: _map.RegionsByCell.Keys.OrderBy(c => c.X).ThenBy(c => c.Y)
        );
    }
}
