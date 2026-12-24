namespace Beacon.TileMaker.Tests.Commands.Drawing;

public sealed class PickColorTests : IDisposable
{
    private static readonly Color[] Palette = [TileCanvas.Transparent, Color.Red];
    private readonly TileCanvas _canvas = new(image: Pictures.Blank(width: 2, height: 2), Palette);

    public PickColorTests() => _canvas.Image.SetPixel(x: 1, y: 0, Color.Red);

    public void Dispose() => _canvas.Dispose();

    private bool Pick(int x, int y) => new PickColor().Execute(_canvas, pixel: new Point(x, y));

    [Fact]
    public void ThePixelsColorBecomesThePen()
    {
        Assert.True(Pick(x: 1, y: 0));
        Assert.Equal(expected: Color.Red.ToArgb(), actual: _canvas.Pen?.ToArgb());

        Assert.True(Pick(x: 0, y: 0));
        Assert.Equal(expected: TileCanvas.Transparent, actual: _canvas.Pen);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(2, 0)]
    [InlineData(0, 2)]
    public void OutsideTheImageKeepsThePen(int x, int y)
    {
        _canvas.Pen = Color.Red;

        Assert.False(Pick(x, y));
        Assert.Equal(expected: Color.Red, actual: _canvas.Pen);
    }
}
