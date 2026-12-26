namespace Beacon.TileMaker.Tests.Views;

public sealed class TilesetPanelTests
{
    [Fact]
    public void DrawsTheLineOfTheSelectedTileOnly()
    {
        using var sheet = new TilesetSheet(name: "s", tilesX: 2, tilesY: 1);
        TileCommands.SetMetadata(sheet: sheet, x: 1, y: 0, type: "slant_floor", tags: []);
        var size = new Size(width: 320, height: 160);
        using var panel = new TilesetPanel { Dock = DockStyle.None, Size = size, Sheet = sheet };

        sheet.SelectAt(pixelX: 0, pixelY: 0);
        Assert.Empty(LinePixels(panel));

        sheet.SelectAt(pixelX: TilesetSheet.CellSize, pixelY: 0);
        var line = LinePixels(panel);
        // The second cell is drawn from 160 to 320 across; its line runs from the bottom left to the top right.
        Assert.DoesNotContain(collection: line, filter: pixel => pixel.X + pixel.Y is < 316 or > 324);
        Assert.True(line.Count > 100);
    }

    private static List<Point> LinePixels(TilesetPanel panel)
    {
        using var picture = new Bitmap(panel.Width, panel.Height);
        panel.DrawToBitmap(bitmap: picture, targetBounds: panel.ClientRectangle);
        return
        [
            .. from x in Enumerable.Range(start: 0, count: picture.Width)
               from y in Enumerable.Range(start: 0, count: picture.Height)
               where picture.GetPixel(x, y).ToArgb() == TilesetPanel.LineColor.ToArgb()
               select new Point(x, y),
        ];
    }
}
