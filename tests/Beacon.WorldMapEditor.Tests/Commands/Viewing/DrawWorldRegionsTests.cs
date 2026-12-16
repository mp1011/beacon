namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawWorldRegionsTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    /// <summary>One region from (20,20) to (60,60) on a plain blue canvas, one pixel a tile.</summary>
    private Bitmap Draw(int selected = -1, RegionGhost? ghost = null)
    {
        var state = TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 20, y: 20, width: 40, height: 40));
        state.SelectedRegion = selected;
        state.Ghost = ghost;
        var canvas = new Bitmap(width: 200, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        new DrawWorldRegions().Execute(graphics, state, TestEditing.View());
        return canvas;
    }

    private static int Background => Color.Blue.ToArgb();

    [Fact]
    public void OutlinesARegionAndNamesIt()
    {
        using var canvas = Draw();

        Assert.Equal(expected: DrawWorldRegions.OutlineColor.ToArgb(), actual: canvas.GetPixel(x: 40, y: 60).ToArgb());
        Assert.Equal(expected: Background, actual: canvas.GetPixel(x: 45, y: 50).ToArgb());
        // The label's backing is just inside the top left corner.
        Assert.NotEqual(expected: Background, actual: canvas.GetPixel(x: 23, y: 23).ToArgb());
    }

    [Fact]
    public void GivesTheSelectedRegionCornerHandles()
    {
        using var canvas = Draw(selected: 0);

        var selected = DrawWorldRegions.SelectedColor.ToArgb();
        Assert.Equal(expected: selected, actual: canvas.GetPixel(x: 40, y: 60).ToArgb());
        // Outside the region, where only a handle reaches.
        Assert.Equal(expected: selected, actual: canvas.GetPixel(x: 63, y: 63).ToArgb());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ColorsTheGhostByWhetherItIsValid(bool valid)
    {
        var bounds = new Rectangle(x: 100, y: 20, width: 50, height: 50);
        using var canvas = Draw(ghost: new RegionGhost(bounds, valid));

        var color = valid ? DrawWorldRegions.ValidColor : DrawWorldRegions.InvalidColor;
        Assert.Equal(expected: color.ToArgb(), actual: canvas.GetPixel(x: 100, y: 45).ToArgb());
    }
}
