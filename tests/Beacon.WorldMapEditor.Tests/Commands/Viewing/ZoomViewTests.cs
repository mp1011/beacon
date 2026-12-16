namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class ZoomViewTests
{
    private static readonly Size Canvas = new(width: 200, height: 100);
    private static readonly WorldTiles World = TestWorlds.Empty(width: 400, height: 100);

    private static void Zoom(WorldView view, Point anchor, double factor) =>
        new ZoomView().Execute(view, Canvas, World, anchor, factor);

    [Theory]
    [InlineData(2.0)]
    [InlineData(0.5)]
    public void KeepsTheTileUnderTheAnchor(double factor)
    {
        var view = new WorldView { Scale = 4, Left = 10, Top = 20 };
        var anchor = new Point(x: 60, y: 40);

        Zoom(view, anchor, factor);

        Assert.Equal(expected: 4 * factor, actual: view.Scale);
        Assert.Equal(expected: 25, actual: view.WorldX(anchor.X), tolerance: 1e-9);
        Assert.Equal(expected: 30, actual: view.WorldY(anchor.Y), tolerance: 1e-9);
        Assert.False(view.Fitted);
    }

    [Fact]
    public void StopsAtTheWholeWorldFit()
    {
        var view = new WorldView { Scale = 4 };

        Zoom(view, anchor: Point.Empty, factor: 0.001);

        Assert.Equal(expected: 0.5, actual: view.Scale);
    }

    [Fact]
    public void StopsAtTheLargestScale()
    {
        var view = new WorldView { Scale = 4 };

        Zoom(view, anchor: Point.Empty, factor: 1000);

        Assert.Equal(expected: ZoomView.MaxScale, actual: view.Scale);
    }
}
