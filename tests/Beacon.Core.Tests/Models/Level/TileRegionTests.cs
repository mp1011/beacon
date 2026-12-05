namespace Beacon.Core.Tests.Models.Level;

public class TileRegionTests
{
    [Fact]
    public void WidthIsTheFirstIndexAndHeightTheSecond()
    {
        var region = new TileRegion(new TileCoordinate(5, -5), new TileType[20, 30]);

        Assert.Equal(20, region.Width);
        Assert.Equal(30, region.Height);
    }
}
