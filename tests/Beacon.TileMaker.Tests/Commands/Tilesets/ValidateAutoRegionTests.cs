namespace Beacon.TileMaker.Tests.Commands.Tilesets;

public class ValidateAutoRegionTests
{
    /// <summary>A 3x2 sheet where every cell but BC has a type.</summary>
    private static TilesetSheet TypedSheet()
    {
        var sheet = new TilesetSheet(name: "sheet", tilesX: 3, tilesY: 2);
        foreach (var (x, y) in new[] { (0, 0), (1, 0), (2, 0), (0, 1), (1, 1) })
            TileCommands.SetMetadata(sheet: sheet, x, y, type: "solid", tags: []);
        return sheet;
    }

    [Fact]
    public void AcceptsARegionOfTypedCellsAndACellWithNone()
    {
        using var sheet = TypedSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX: 2, tilesY: 2);

        Assert.Empty(TileCommands.ValidateAutoRegion(sheet, x: 0, y: 0));
        Assert.Empty(TileCommands.ValidateAutoRegion(sheet, x: 2, y: 0));
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(1, 3)]
    public void ReportsARegionThatLeavesTheSheet(int tilesX, int tilesY)
    {
        using var sheet = TypedSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX, tilesY);

        var message = Assert.Single(TileCommands.ValidateAutoRegion(sheet, x: 0, y: 0));
        Assert.Contains(expectedSubstring: "past the edge", actualString: message);
    }

    [Fact]
    public void ReportsACellWithNoType()
    {
        using var sheet = TypedSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 1, y: 0, tilesX: 2, tilesY: 2);

        var message = Assert.Single(TileCommands.ValidateAutoRegion(sheet, x: 1, y: 0));
        Assert.Contains(expectedSubstring: "BC", actualString: message);
    }

    [Fact]
    public void ReportsAnOverlapFromBothRegions()
    {
        using var sheet = TypedSheet();
        TileCommands.SetAutoTiles(sheet: sheet, x: 0, y: 0, tilesX: 2, tilesY: 1);
        TileCommands.SetAutoTiles(sheet: sheet, x: 1, y: 0, tilesX: 1, tilesY: 2);

        var fromFirst = Assert.Single(TileCommands.ValidateAutoRegion(sheet, x: 0, y: 0));
        Assert.Contains(expectedSubstring: "AB", actualString: fromFirst);
        var fromSecond = Assert.Single(TileCommands.ValidateAutoRegion(sheet, x: 1, y: 0));
        Assert.Contains(expectedSubstring: "AA", actualString: fromSecond);
    }
}
