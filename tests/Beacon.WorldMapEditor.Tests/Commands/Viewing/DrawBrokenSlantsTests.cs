namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawBrokenSlantsTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(1)]
    public void MarksTheTileAtAnyZoom(double scale)
    {
        using var canvas = new Bitmap(width: 400, height: 400);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        var view = TestEditing.View(scale);
        var tile = new TileCoordinate(X: (int)view.WorldX(200), Y: (int)view.WorldY(200));

        new DrawBrokenSlants().Execute(graphics, new EditorState { BrokenSlants = [tile] }, view);

        var marked = Enumerable.Range(start: 0, count: 400 * 400)
            .Select(index => canvas.GetPixel(x: index % 400, y: index / 400).ToArgb())
            .Count(color => color == DrawBrokenSlants.MarkColor.ToArgb());
        Assert.InRange(actual: marked, low: 20, high: 200);
    }
}
