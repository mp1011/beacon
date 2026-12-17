namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DrawTilePaletteTests
{
    private const int Cell = DrawTilePalette.CellSize;

    [Fact]
    public void DrawsEachTileInItsSheetPositionAndOutlinesTheSelectedOne()
    {
        // Tile 5 is the second of the second row of a 3 column sheet.
        using var sheet = new Bitmap(width: 48, height: 32);
        using (var graphics = Graphics.FromImage(sheet))
        {
            graphics.FillRectangle(brush: Brushes.Red, x: 16, y: 16, width: 16, height: 16);
        }

        using var images = new WorldImages { TileSheet = sheet };
        var state = new EditorState { TileSheet = TestEditing.PaletteSheet(), SelectedTile = 1 };
        using var canvas = new Bitmap(width: 3 * Cell, height: 2 * Cell);
        using var target = Graphics.FromImage(canvas);

        new DrawTilePalette(images).Execute(graphics: target, state);

        var drawn = canvas.GetPixel(x: Cell + Cell / 2, y: Cell + Cell / 2);
        Assert.Equal(expected: Color.Red.ToArgb(), actual: drawn.ToArgb());
        var edge = canvas.GetPixel(x: 1, y: Cell / 2);
        Assert.Equal(expected: DrawTilePalette.SelectionColor.ToArgb(), actual: edge.ToArgb());
        // Cell 6 is not in the sheet's description.
        Assert.Equal(expected: 0, actual: canvas.GetPixel(x: 2 * Cell + Cell / 2, y: Cell + Cell / 2).A);
    }
}
