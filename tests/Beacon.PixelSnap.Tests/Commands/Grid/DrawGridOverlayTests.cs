namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class DrawGridOverlayTests
{
    [Fact]
    public void Draws_lines_on_grid_boundaries_over_a_dark_backdrop()
    {
        var green = new Rgba(10, 200, 10, 255);
        var source = new RgbaImage(10, 10);
        source[7, 4] = green;

        // Size 4 from (1, 2): vertical lines at x = 1, 5, 9; horizontal lines at y = 2, 6.
        var overlay = new DrawGridOverlay().Execute(source, new PixelGrid(4, 1, 2));

        Assert.Equal(DrawGridOverlay.LineColor, overlay[1, 7]);
        Assert.Equal(DrawGridOverlay.LineColor, overlay[9, 0]);
        Assert.Equal(DrawGridOverlay.LineColor, overlay[3, 2]);
        Assert.Equal(DrawGridOverlay.LineColor, overlay[3, 6]);
        Assert.Equal(DrawGridOverlay.Backdrop, overlay[3, 4]);
        Assert.Equal(green, overlay[7, 4]);
    }
}
