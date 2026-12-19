using Beacon.TileMaker;
using Xunit;

namespace Beacon.TileMaker.Tests;

public class TilesetSheetTests
{
    [Fact]
    public void SelectingBottomRightEmptyCellMovesSelectionThere()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 3, tilesY: 2);
        Assert.True(sheet.SelectAt(pixelX: 47, pixelY: 31));
        Assert.Equal(expected: new Point(x: 2, y: 1), actual: sheet.Selected);
    }

    [Fact]
    public void SelectingOutsideKeepsPreviousSelection()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 3, tilesY: 2);
        sheet.SelectAt(pixelX: 0, pixelY: 0);
        Assert.False(sheet.SelectAt(pixelX: 48, pixelY: 0));
        Assert.Equal(expected: new Point(x: 0, y: 0), actual: sheet.Selected);
    }

    [Fact]
    public void GrowingKeepsExistingCellsAtTheirPositions()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 3, tilesY: 2);
        sheet.Image.SetPixel(x: 20, y: 17, Color.Red);
        sheet.SelectAt(pixelX: 20, pixelY: 17);
        sheet.Resize(tilesX: 5, tilesY: 4);
        Assert.Equal(expected: (5, 4), actual: (sheet.TilesX, sheet.TilesY));
        Assert.Equal(expected: Color.Red.ToArgb(), actual: sheet.Image.GetPixel(x: 20, y: 17).ToArgb());
        Assert.Equal(expected: new Point(x: 1, y: 1), actual: sheet.Selected);
        Assert.Equal(expected: 0, actual: sheet.Image.GetPixel(x: 70, y: 60).A);
    }

    [Fact]
    public void ShrinkingBelowSelectionClearsIt()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 3, tilesY: 2);
        sheet.SelectAt(pixelX: 47, pixelY: 31);
        sheet.Image.SetPixel(x: 1, y: 1, Color.Blue);
        sheet.Resize(tilesX: 2, tilesY: 2);
        Assert.Null(sheet.Selected);
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: sheet.Image.GetPixel(x: 1, y: 1).ToArgb());
    }

    [Theory]
    [InlineData("", 1, 1)]
    [InlineData("a", 0, 1)]
    [InlineData("a", 1, 0)]
    public void InvalidArgumentsAreRejected(string name, int x, int y) =>
        Assert.ThrowsAny<ArgumentException>(() => new TilesetSheet(name, tilesX: x, tilesY: y));
}
