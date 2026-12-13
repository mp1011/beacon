namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class DrawFrameViewTests
{
    private readonly DrawFrameView _draw = new();

    /// <summary>A 4x4 sheet whose every pixel has its own opaque colour.</summary>
    private static Bitmap Sheet()
    {
        var sheet = new Bitmap(width: 4, height: 4);
        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 4; x++)
            {
                sheet.SetPixel(x, y, Color.FromArgb(alpha: 255, red: 40 + x * 50, green: 40 + y * 50, blue: 200));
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
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 1, Width: 2, Height: 2),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
            Origin: new PixelPoint(X: 2, Y: 2)
        );
        var state = TestSheets.State(mode, frame);
        state.ImageSize = new Size(width: 4, height: 4);
        var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        using var sheet = Sheet();
        new DrawFrameView().Execute(graphics, state, sheet, new FrameView(Scale: 20, OriginX: 0, OriginY: 0));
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
        Assert.Equal(
            expected: Color.FromArgb(alpha: 255, red: 140, green: 90, blue: 200).ToArgb(),
            actual: canvas.GetPixel(x, y).ToArgb()
        );
    }

    [Fact]
    public void NeighbouringBlocksMeetWithoutBlending()
    {
        using var canvas = Render(EditMode.None);

        // Sheet pixels (1,2) and (2,2) meet between screen x 39 and 40, rows 40..59.
        Assert.Equal(
            expected: Color.FromArgb(alpha: 255, red: 90, green: 140, blue: 200).ToArgb(),
            actual: canvas.GetPixel(x: 30, y: 50).ToArgb()
        );
        Assert.Equal(
            expected: Color.FromArgb(alpha: 255, red: 90, green: 140, blue: 200).ToArgb(),
            actual: canvas.GetPixel(x: 38, y: 50).ToArgb()
        );
        Assert.Equal(
            expected: Color.FromArgb(alpha: 255, red: 140, green: 140, blue: 200).ToArgb(),
            actual: canvas.GetPixel(x: 41, y: 50).ToArgb()
        );
    }

    [Fact]
    public void OutsideTheRegionIsBackground()
    {
        using var canvas = Render(EditMode.None);

        Assert.Equal(expected: DrawFrameView.BackgroundColor.ToArgb(), actual: canvas.GetPixel(x: 80, y: 25).ToArgb());
        Assert.Equal(expected: DrawFrameView.BackgroundColor.ToArgb(), actual: canvas.GetPixel(x: 10, y: 10).ToArgb());
    }

    [Fact]
    public void HitboxModeOutlinesTheHitbox()
    {
        using var canvas = Render(EditMode.Hitbox);

        // The hitbox's right edge is the grid line at screen x 40.
        Assert.Equal(expected: DrawFrameView.HitboxColor.ToArgb(), actual: canvas.GetPixel(x: 40, y: 30).ToArgb());
    }

    [Fact]
    public void RegionModeBordersTheRegion()
    {
        using var canvas = Render(EditMode.Region);

        // The border sits just outside the region's left edge (screen x 20).
        Assert.Equal(expected: DrawFrameView.RegionColor.ToArgb(), actual: canvas.GetPixel(x: 19, y: 45).ToArgb());
    }

    [Fact]
    public void OriginModeMarksTheOrigin()
    {
        using var canvas = Render(EditMode.Origin);

        Assert.Equal(expected: DrawFrameView.OriginColor.ToArgb(), actual: canvas.GetPixel(x: 60, y: 60).ToArgb());
    }

    [Fact]
    public void DamageHitboxModeOutlinesTheDamageHitboxInRed()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 1, Width: 2, Height: 2),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
            Origin: new PixelPoint(X: 2, Y: 2)
        ) { DamageHitbox = new PixelRect(X: 1, Y: 1, Width: 1, Height: 1) };
        var state = TestSheets.State(EditMode.DamageHitbox, frame);
        using var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        using var sheet = Sheet();

        _draw.Execute(graphics, state, sheet, new FrameView(Scale: 20, OriginX: 0, OriginY: 0));

        // The damage hitbox covers screen 40..59; its left edge is the grid line at screen x 40.
        Assert.Equal(
            expected: DrawFrameView.DamageHitboxColor.ToArgb(),
            actual: canvas.GetPixel(x: 40, y: 50).ToArgb()
        );
        Assert.Equal(expected: Color.Red.ToArgb(), actual: DrawFrameView.DamageHitboxColor.ToArgb());
    }

    [Fact]
    public void WeakspotHitboxModeOutlinesTheWeakspotHitboxInGreen()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 1, Width: 2, Height: 2),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
            Origin: new PixelPoint(X: 2, Y: 2)
        ) { WeakspotHitbox = new PixelRect(X: 1, Y: 1, Width: 1, Height: 1) };
        var state = TestSheets.State(EditMode.WeakspotHitbox, frame);
        using var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        using var sheet = Sheet();

        _draw.Execute(graphics, state, sheet, new FrameView(Scale: 20, OriginX: 0, OriginY: 0));

        Assert.Equal(
            expected: DrawFrameView.WeakspotHitboxColor.ToArgb(),
            actual: canvas.GetPixel(x: 40, y: 50).ToArgb()
        );
    }
}
