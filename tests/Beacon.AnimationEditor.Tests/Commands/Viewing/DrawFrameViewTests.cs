namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class DrawFrameViewTests
{
    private readonly DrawFrameView _draw = new();

    /// <summary>A 4x4 sheet whose every pixel has its own opaque colour.</summary>
    private static Bitmap Sheet()
    {
        var sheet = new Bitmap(4, 4);
        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 4; x++)
            {
                sheet.SetPixel(x, y, Color.FromArgb(255, 40 + x * 50, 40 + y * 50, 200));
            }
        }

        return sheet;
    }

    /// <summary>
    /// Region (1,1,2,2) at 20x with sheet (0,0) at screen (0,0): the region covers screen 20..59. The hitbox is the
    /// region's top-left pixel (screen 20..39) and the origin its bottom-right corner (screen 60,60).
    /// </summary>
    private static Bitmap Render(EditMode mode)
    {
        var frame = new SpriteFrame(new PixelRect(1, 1, 2, 2), new PixelRect(0, 0, 1, 1), new PixelPoint(2, 2));
        var state = TestSheets.State(mode, frame);
        state.ImageSize = new Size(4, 4);
        var canvas = new Bitmap(100, 100);
        using var graphics = Graphics.FromImage(canvas);
        using var sheet = Sheet();
        new DrawFrameView().Execute(graphics, state, sheet, new FrameView(20, 0, 0));
        return canvas;
    }

    [Theory]
    [InlineData(41, 21)]
    [InlineData(58, 21)]
    [InlineData(41, 38)]
    [InlineData(58, 38)]
    [InlineData(48, 28)]
    public void EachSheetPixelIsAnUnblendedBlock(int x, int y)
    {
        using var canvas = Render(EditMode.None);

        // Screen 40..59 x 20..39 is sheet pixel (2,1).
        Assert.Equal(Color.FromArgb(255, 140, 90, 200).ToArgb(), canvas.GetPixel(x, y).ToArgb());
    }

    [Fact]
    public void NeighbouringBlocksMeetWithoutBlending()
    {
        using var canvas = Render(EditMode.None);

        // Sheet pixels (1,2) and (2,2) meet between screen x 39 and 40, rows 40..59.
        Assert.Equal(Color.FromArgb(255, 90, 140, 200).ToArgb(), canvas.GetPixel(30, 50).ToArgb());
        Assert.Equal(Color.FromArgb(255, 90, 140, 200).ToArgb(), canvas.GetPixel(38, 50).ToArgb());
        Assert.Equal(Color.FromArgb(255, 140, 140, 200).ToArgb(), canvas.GetPixel(41, 50).ToArgb());
    }

    [Fact]
    public void OutsideTheRegionIsBackground()
    {
        using var canvas = Render(EditMode.None);

        Assert.Equal(DrawFrameView.BackgroundColor.ToArgb(), canvas.GetPixel(80, 25).ToArgb());
        Assert.Equal(DrawFrameView.BackgroundColor.ToArgb(), canvas.GetPixel(10, 10).ToArgb());
    }

    [Fact]
    public void HitboxModeOutlinesTheHitbox()
    {
        using var canvas = Render(EditMode.Hitbox);

        // The hitbox's right edge is the grid line at screen x 40.
        Assert.Equal(DrawFrameView.HitboxColor.ToArgb(), canvas.GetPixel(40, 30).ToArgb());
    }

    [Fact]
    public void RegionModeBordersTheRegion()
    {
        using var canvas = Render(EditMode.Region);

        // The border sits just outside the region's left edge (screen x 20).
        Assert.Equal(DrawFrameView.RegionColor.ToArgb(), canvas.GetPixel(19, 45).ToArgb());
    }

    [Fact]
    public void OriginModeMarksTheOrigin()
    {
        using var canvas = Render(EditMode.Origin);

        Assert.Equal(DrawFrameView.OriginColor.ToArgb(), canvas.GetPixel(60, 60).ToArgb());
    }

    [Fact]
    public void SecondaryHitboxModeOutlinesTheSecondaryHitboxInRed()
    {
        var frame = new SpriteFrame(new PixelRect(1, 1, 2, 2), new PixelRect(0, 0, 1, 1), new PixelPoint(2, 2)) { SecondaryHitbox = new PixelRect(1, 1, 1, 1) };
        var state = TestSheets.State(EditMode.SecondaryHitbox, frame);
        using var canvas = new Bitmap(100, 100);
        using var graphics = Graphics.FromImage(canvas);
        using var sheet = Sheet();

        _draw.Execute(graphics, state, sheet, new FrameView(20, 0, 0));

        // The secondary hitbox covers screen 40..59; its left edge is the grid line at screen x 40.
        Assert.Equal(DrawFrameView.SecondaryHitboxColor.ToArgb(), canvas.GetPixel(40, 50).ToArgb());
        Assert.Equal(Color.Red.ToArgb(), DrawFrameView.SecondaryHitboxColor.ToArgb());
    }
}
