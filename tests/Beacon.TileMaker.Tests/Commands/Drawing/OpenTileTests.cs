namespace Beacon.TileMaker.Tests.Commands.Drawing;

public sealed class OpenTileTests : IDisposable
{
    private readonly TilesetSheet _sheet = new(name: "rock", tilesX: 4, tilesY: 3);
    private readonly OpenTile _open = new(new FindTileGroup(), new ExtractTiles(new FindInsertArea()), new CollectPalette());

    public void Dispose() => _sheet.Dispose();

    private void AddRegion()
    {
        TileCommands.SetMetadata(_sheet, x: 1, y: 1, type: "solid", tags: []);
        TileCommands.SetAutoTiles(_sheet, x: 1, y: 1, tilesX: 2, tilesY: 2);
    }

    [Fact]
    public void OpensACopyOfTheSelectedTile()
    {
        Pictures.FillCell(_sheet, x: 2, y: 0, Color.Red);
        Pictures.SelectCell(_sheet, x: 2, y: 0);

        using var canvas = _open.Execute(_sheet)!;

        var cell = new Size(width: TilesetSheet.CellSize, height: TilesetSheet.CellSize);
        Assert.Equal(expected: cell, actual: canvas.Image.Size);
        var colors = Pictures.Argb([TileCanvas.Transparent, Color.Red]);
        Assert.Equal(expected: colors, actual: Pictures.Argb(canvas.Palette));
        Assert.Null(canvas.Pen);
        canvas.Image.SetPixel(x: 0, y: 0, Color.Blue);
        Assert.Empty(Pictures.PixelsOf(image: _sheet.Image, Color.Blue));
    }

    [Fact]
    public void OpensTheWholeRegionAndSelectsItsUpperLeft()
    {
        AddRegion();
        Pictures.FillCell(_sheet, x: 1, y: 1, Color.Red);
        Pictures.FillCell(_sheet, x: 2, y: 2, Color.Blue);
        Pictures.SelectCell(_sheet, x: 2, y: 2);

        using var canvas = _open.Execute(_sheet)!;

        Assert.Equal(expected: 2 * TilesetSheet.CellSize, actual: canvas.Image.Width);
        Assert.Equal(expected: 2 * TilesetSheet.CellSize, actual: canvas.Image.Height);
        Assert.Equal(expected: Color.Red.ToArgb(), actual: canvas.Image.GetPixel(x: 0, y: 0).ToArgb());
        Assert.Equal(expected: new Point(x: 1, y: 1), actual: _sheet.Selected);
        Assert.Equal(expected: new Rectangle(x: 1, y: 1, width: 2, height: 2), actual: canvas.Source!.Cells);
    }

    [Fact]
    public void OpensNothingWhereNothingIsDrawnAndKeepsTheSelection()
    {
        AddRegion();
        Pictures.SelectCell(_sheet, x: 2, y: 2);

        Assert.Null(_open.Execute(_sheet));
        Assert.Equal(expected: new Point(x: 2, y: 2), actual: _sheet.Selected);
    }

    [Fact]
    public void OpensNothingWithoutASelection() => Assert.Null(_open.Execute(_sheet));
}
