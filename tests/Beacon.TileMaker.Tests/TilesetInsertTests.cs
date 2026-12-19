using Beacon.TileMaker;
using Xunit;

namespace Beacon.TileMaker.Tests;

public class TilesetInsertTests
{
    private static Bitmap Artwork(int width, int height, Color color)
    {
        var bitmap = new Bitmap(width, height);
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++) bitmap.SetPixel(x, y, color);
        return bitmap;
    }

    private static int Argb(TilesetSheet sheet, int x, int y) => sheet.Image.GetPixel(x, y).ToArgb();

    [Fact]
    public void ExtractSelectedCopiesBlockFromSelectionAndRejectsOverflow()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 4, tilesY: 3);
        using var art = Artwork(width: 32, height: 16, Color.Blue);
        sheet.SelectAt(pixelX: 16, pixelY: 16);
        sheet.Insert(art);
        using var block = sheet.ExtractSelected(tilesX: 2, tilesY: 1)!;
        Assert.Equal(expected: new Size(width: 32, height: 16), actual: block.Size);
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: block.GetPixel(x: 31, y: 15).ToArgb());
        Assert.Null(sheet.ExtractSelected(tilesX: 4, tilesY: 1));
        using var unselected = new TilesetSheet(name: "x", tilesX: 2, tilesY: 2);
        Assert.Null(unselected.ExtractSelected(tilesX: 1, tilesY: 1));
    }

    [Fact]
    public void InsertFlushWithBottomRightFillsAllFourTilesOnly()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 4, tilesY: 3);
        using var art = Artwork(width: 32, height: 32, Color.Red);
        sheet.SelectAt(pixelX: 40, pixelY: 20);
        Assert.True(sheet.Insert(art));
        Assert.Equal(expected: Color.Red.ToArgb(), actual: Argb(sheet, x: 32, y: 16));
        Assert.Equal(expected: Color.Red.ToArgb(), actual: Argb(sheet, x: 63, y: 47));
        Assert.Equal(expected: 0, actual: sheet.Image.GetPixel(x: 31, y: 16).A);
        Assert.Equal(expected: 0, actual: sheet.Image.GetPixel(x: 32, y: 15).A);
    }

    [Fact]
    public void InsertDisabledOnePastEachFitBoundary()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 4, tilesY: 3);
        using var art = Artwork(width: 32, height: 32, Color.Red);
        sheet.SelectAt(pixelX: 32, pixelY: 16);
        Assert.True(sheet.CanInsert(art));
        sheet.SelectAt(pixelX: 48, pixelY: 16);
        Assert.False(sheet.CanInsert(art));
        sheet.SelectAt(pixelX: 32, pixelY: 32);
        Assert.False(sheet.CanInsert(art));
        Assert.False(sheet.CanInsert(null));
    }

    [Fact]
    public void NoSelectionCannotInsert()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 4, tilesY: 3);
        using var art = Artwork(width: 16, height: 16, Color.Red);
        Assert.False(sheet.CanInsert(art));
        Assert.False(sheet.Insert(art));
    }

    [Fact]
    public void OnlyLastDestinationCellOccupiedIsReported()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 4, tilesY: 3);
        using var art = Artwork(width: 32, height: 32, Color.Red);
        sheet.Image.SetPixel(x: 50, y: 40, Color.Blue);
        sheet.SelectAt(pixelX: 32, pixelY: 16);
        Assert.Equal(expected: [new Point(x: 3, y: 2)], actual: sheet.OccupiedCellsFor(art));
    }

    [Fact]
    public void MetadataAloneCountsAsOccupied()
    {
        using var sheet = new TilesetSheet(name: "rock", tilesX: 2, tilesY: 2);
        using var art = Artwork(width: 16, height: 16, Color.Red);
        sheet.SetMetadata(x: 1, y: 0, type: "solid", tags: []);
        sheet.SelectAt(pixelX: 16, pixelY: 0);
        Assert.Single(sheet.OccupiedCellsFor(art));
    }
}
