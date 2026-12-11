namespace Beacon.Core.Tests.Models.Level;

public class TileRegionTests
{
    [Fact]
    public void WidthIsTheFirstIndexAndHeightTheSecond()
    {
        var region = new TileRegion(origin: new TileCoordinate(X: 5, Y: -5), tiles: new TileType[20, 30]);

        Assert.Equal(expected: 20, actual: region.Width);
        Assert.Equal(expected: 30, actual: region.Height);
    }
}
