namespace Beacon.TileMaker.Tests.Commands.Tilesets;

public sealed class FindTileGroupTests : IDisposable
{
    private readonly TilesetSheet _sheet = new(name: "rock", tilesX: 5, tilesY: 4);

    public void Dispose() => _sheet.Dispose();

    private Rectangle Find(int x, int y) => new FindTileGroup().Execute(_sheet, cell: new Point(x, y));

    private void AddRegion(int x, int y, int tilesX, int tilesY)
    {
        TileCommands.SetMetadata(_sheet, x, y, type: "solid", tags: []);
        TileCommands.SetAutoTiles(_sheet, x, y, tilesX, tilesY);
    }

    private static Rectangle Single(int x, int y) => new(x, y, width: 1, height: 1);

    [Fact]
    public void EveryCellOfARegionGivesTheWholeRegion()
    {
        AddRegion(x: 1, y: 1, tilesX: 3, tilesY: 2);
        var region = new Rectangle(x: 1, y: 1, width: 3, height: 2);

        Assert.Equal(expected: region, actual: Find(x: 1, y: 1));
        Assert.Equal(expected: region, actual: Find(x: 2, y: 1));
        Assert.Equal(expected: region, actual: Find(x: 3, y: 2));
    }

    [Fact]
    public void CellsBesideARegionStandAlone()
    {
        AddRegion(x: 1, y: 1, tilesX: 3, tilesY: 2);

        Assert.Equal(expected: Single(x: 0, y: 1), actual: Find(x: 0, y: 1));
        Assert.Equal(expected: Single(x: 4, y: 1), actual: Find(x: 4, y: 1));
        Assert.Equal(expected: Single(x: 1, y: 3), actual: Find(x: 1, y: 3));
    }

    [Fact]
    public void ARegionThatLeavesTheSheetIsIgnored()
    {
        AddRegion(x: 3, y: 0, tilesX: 3, tilesY: 1);

        Assert.Equal(expected: Single(x: 3, y: 0), actual: Find(x: 3, y: 0));
    }
}
