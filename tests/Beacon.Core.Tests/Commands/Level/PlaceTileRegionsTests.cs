namespace Beacon.Core.Tests.Commands.Level;

public class PlaceTileRegionsTests
{
    private readonly TileMap _map = new();

    private static TileRegion Region(int left, int top, int width = 16, int height = 16) =>
        new(new TileCoordinate(left, top), new TileType[width, height]);

    private void Place(params TileRegion[] regions) => new PlaceTileRegions(_map).Execute(regions);

    [Theory]
    [InlineData(15, 16)]
    [InlineData(16, 15)]
    [InlineData(257, 16)]
    [InlineData(16, 257)]
    public void RejectsARegionOutsideTheSizeLimits(int width, int height) =>
        Assert.Throws<ArgumentException>(() => Place(Region(0, 0, width, height)));

    [Theory]
    [InlineData(16, 16)]
    [InlineData(256, 256)]
    [InlineData(16, 256)]
    public void AcceptsARegionAtTheSizeLimits(int width, int height)
    {
        var region = Region(0, 0, width, height);

        Place(region);

        Assert.Equal([region], _map.Regions);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(-15, -15)]
    [InlineData(15, 0)]
    [InlineData(0, -15)]
    public void RejectsOverlappingRegions(int left, int top) =>
        Assert.Throws<ArgumentException>(() => Place(Region(0, 0), Region(left, top)));

    [Fact]
    public void RejectsOverlapAcrossACellBoundary() =>
        Assert.Throws<ArgumentException>(() => Place(Region(250, 250, 20, 20), Region(260, 20, 20, 256)));

    [Fact]
    public void RejectsARegionRunningPastTheIntegerRange() =>
        Assert.Throws<ArgumentException>(() => Place(Region(int.MaxValue - 10, 0)));

    [Fact]
    public void AcceptsARegionEndingAtTheIntegerRange()
    {
        Place(Region(int.MaxValue - 15, int.MaxValue - 15), Region(int.MinValue, int.MinValue));

        Assert.Equal(2, _map.Regions.Count);
    }

    [Fact]
    public void AcceptsTouchingRegions()
    {
        Place(Region(0, 0), Region(16, 0), Region(0, 16), Region(-16, -16));

        Assert.Equal(4, _map.Regions.Count);
    }

    [Fact]
    public void PlacingAgainReplacesThePreviousRegions()
    {
        var second = Region(0, 0);

        Place(Region(0, 0), Region(16, 0));
        Place(second);

        Assert.Equal([second], _map.Regions);
        Assert.All(_map.RegionsByCell.Values, cell => Assert.Equal([second], cell));
    }

    [Fact]
    public void ARejectedPlacementLeavesTheMapUnchanged()
    {
        var first = Region(0, 0);
        Place(first);

        Assert.Throws<ArgumentException>(() => Place(Region(100, 100), Region(105, 105)));

        Assert.Equal([first], _map.Regions);
        Assert.Equal(TileType.Empty, new FindTileType(_map).Execute(new TileCoordinate(0, 0)));
        Assert.Equal(TileType.Solid, new FindTileType(_map).Execute(new TileCoordinate(100, 100)));
    }

    [Fact]
    public void IndexesARegionUnderEveryCellItOverlaps()
    {
        var region = Region(-8, 250, 16, 16);

        Place(region);

        Assert.Equal(
            [new TileCoordinate(-1, 0), new TileCoordinate(-1, 1), new TileCoordinate(0, 0), new TileCoordinate(0, 1)],
            _map.RegionsByCell.Keys.OrderBy(c => c.X).ThenBy(c => c.Y));
    }
}
