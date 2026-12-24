namespace Beacon.TileMaker.Tests.Commands.Drawing;

public sealed class DrawStrokeTests : IDisposable
{
    private static readonly Color[] Palette = [TileCanvas.Transparent, Color.Red];
    private readonly TileCanvas _canvas = new(image: Pictures.Blank(width: 5, height: 5), Palette);

    public void Dispose() => _canvas.Dispose();

    private bool Draw(Point from, Point to) => new DrawStroke().Execute(_canvas, from, to);

    private IReadOnlyList<Point> RedPixels => Pictures.PixelsOf(image: _canvas.Image, Color.Red);

    [Fact]
    public void AStrokeToTheSamePixelDrawsThatPixel()
    {
        _canvas.Pen = Color.Red;

        Assert.True(Draw(from: new Point(x: 3, y: 1), to: new Point(x: 3, y: 1)));

        Assert.Equal(expected: [new Point(x: 3, y: 1)], actual: RedPixels);
    }

    [Theory]
    [InlineData(0, 0, 4, 2)]
    [InlineData(4, 2, 0, 0)]
    [InlineData(1, 4, 0, 0)]
    public void AStrokeHasNoGaps(int fromX, int fromY, int toX, int toY)
    {
        _canvas.Pen = Color.Red;

        Draw(from: new Point(x: fromX, y: fromY), to: new Point(x: toX, y: toY));

        var drawn = RedPixels;
        Assert.Contains(expected: new Point(x: fromX, y: fromY), collection: drawn);
        Assert.Contains(expected: new Point(x: toX, y: toY), collection: drawn);
        Assert.Equal(expected: 5, actual: drawn.Count);
        var longWay = Math.Abs(toX - fromX) == 4 ? drawn.Select(p => p.X) : drawn.Select(p => p.Y);
        Assert.Equal(expected: [0, 1, 2, 3, 4], actual: longWay.Order());
    }

    [Fact]
    public void PixelsOutsideTheImageAreSkipped()
    {
        _canvas.Pen = Color.Red;

        Draw(from: new Point(x: -2, y: 2), to: new Point(x: 1, y: 2));

        Assert.Equal(expected: [new Point(x: 0, y: 2), new Point(x: 1, y: 2)], actual: RedPixels);
    }

    [Fact]
    public void TheTransparentPenErases()
    {
        _canvas.Image.SetPixel(x: 1, y: 1, Color.Red);
        _canvas.Pen = TileCanvas.Transparent;

        Draw(from: new Point(x: 1, y: 1), to: new Point(x: 1, y: 1));

        Assert.Equal(expected: 0, actual: _canvas.Image.GetPixel(x: 1, y: 1).ToArgb());
    }

    [Fact]
    public void NothingIsDrawnWithoutAPen()
    {
        Assert.False(Draw(from: Point.Empty, to: new Point(x: 4, y: 4)));
        var untouched = Pictures.PixelsOf(image: _canvas.Image, color: TileCanvas.Transparent);
        Assert.Equal(expected: 25, actual: untouched.Count);
    }
}
