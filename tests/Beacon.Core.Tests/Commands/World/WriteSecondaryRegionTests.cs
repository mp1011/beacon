namespace Beacon.Core.Tests.Commands.World;

public class WriteSecondaryRegionTests
{
    private static WorldRegion Region(Rectangle bounds) =>
        new(Name: "hills", Bounds: bounds, Layer: new SecondaryLayer());

    private static byte[] Write(WorldRegion region, Dictionary<TileCoordinate, int> tiles) =>
        new WriteSecondaryRegion().Execute(region, sheets: ["tiles"], tiles);

    /// <summary>Magic, version, name, layer, bounds, sheet count and names, mask flag and the stored rectangle.</summary>
    private static int HeaderBytes(WorldRegion region) =>
        4 + 2 + (1 + region.Name.Length) + 4 + 8 + 8 + 1 + 12 + 1 + (1 + 5) + 1 + 12;

    [Fact]
    public void StoresOnlyTheRectangleOfNonEmptyTiles()
    {
        var region = Region(new Rectangle(x: 0, y: 0, width: 10, height: 8));

        var bytes = Write(region, tiles: new() { [new(X: 3, Y: 2)] = 7, [new(X: 5, Y: 4)] = 7 });

        // 3 x 3 stored tiles, not 10 x 8.
        Assert.Equal(expected: 3 * 3 * 2, actual: bytes.Length - HeaderBytes(region));
    }

    [Fact]
    public void AnAllEmptyRegionStoresNoTiles()
    {
        var region = Region(new Rectangle(x: 2, y: 2, width: 16, height: 16));

        var bytes = Write(region, tiles: []);

        Assert.Equal(expected: 0, actual: bytes.Length - HeaderBytes(region));
    }

    [Fact]
    public void RefusesAMainRegion()
    {
        var main = new WorldRegion(Name: "a", Bounds: new Rectangle(x: 0, y: 0, width: 16, height: 16));

        Assert.Throws<ArgumentException>(() => Write(region: main, tiles: []));
    }

    [Theory]
    [InlineData(TileRegion.MaxSize, 0)]
    [InlineData(0, TileRegion.MaxSize)]
    public void RefusesTilesSpanningMoreThanAMainRegion(int x, int y)
    {
        var region = Region(new Rectangle(x: 0, y: 0, width: 1000, height: 1000));

        Assert.Throws<ArgumentException>(() => Write(region, tiles: new() { [new(X: 0, Y: 0)] = 7, [new(x, y)] = 7 }));
    }
}
