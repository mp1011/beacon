namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawScreenOutlineTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(8)]
    public void DotsTheEdgesOfOneScreenInTheMiddleOfTheCanvas(double scale)
    {
        using var canvas = new Bitmap(width: 600, height: 400);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);

        new DrawScreenOutline().Execute(graphics, canvas: canvas.Size, TestEditing.View(scale));

        var width = (int)(Camera.ViewWidth * scale / TileMap.TileSize);
        var height = (int)(Camera.ViewHeight * scale / TileMap.TileSize);
        var left = (canvas.Width - width) / 2;
        var top = (canvas.Height - height) / 2;
        var outline = DrawScreenOutline.OutlineColor.ToArgb();
        var topEdge = Enumerable.Range(start: left, count: width)
            .Select(x => canvas.GetPixel(x, y: top).ToArgb())
            .ToList();
        var leftEdge = Enumerable.Range(start: top, count: height)
            .Select(y => canvas.GetPixel(x: left, y).ToArgb())
            .ToList();
        foreach (var edge in new[] { topEdge, leftEdge })
        {
            Assert.Contains(expected: outline, collection: edge);
            Assert.Contains(expected: Color.Blue.ToArgb(), collection: edge);
        }

        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 300, y: 200).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: left - 4, y: 200).ToArgb());
    }
}
