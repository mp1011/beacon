namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class DrawGridOverlayTests
{
    [Fact]
    public void Draws_lines_on_grid_boundaries_over_a_dark_backdrop()
    {
        var green = new Rgba(R: 10, G: 200, B: 10, A: 255);
        var source = new RgbaImage(width: 10, height: 10);
        source[7, 4] = green;

        // Size 4 from (1, 2): vertical lines at x = 1, 5, 9; horizontal lines at y = 2, 6.
        var overlay = new DrawGridOverlay().Execute(source, new PixelGrid(PixelSize: 4, OffsetX: 1, OffsetY: 2));

        Assert.Equal(expected: DrawGridOverlay.LineColor, actual: overlay[1, 7]);
        Assert.Equal(expected: DrawGridOverlay.LineColor, actual: overlay[9, 0]);
        Assert.Equal(expected: DrawGridOverlay.LineColor, actual: overlay[3, 2]);
        Assert.Equal(expected: DrawGridOverlay.LineColor, actual: overlay[3, 6]);
        Assert.Equal(expected: DrawGridOverlay.Backdrop, actual: overlay[3, 4]);
        Assert.Equal(expected: green, actual: overlay[7, 4]);
    }
}
