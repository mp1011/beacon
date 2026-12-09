namespace Beacon.AnimationEditor.Commands.Viewing;

/// <summary>
/// Draws the current frame's region, each sheet pixel a solid square (nearest neighbour, no smoothing), over a
/// checkerboard of the same squares so transparent pixels show the grid. On top: the region's border in Region mode,
/// the hitbox, the secondary hitbox (red) if any and the origin, full colour when being edited and faint otherwise. Lines straddle the grid lines they
/// mark, so they show where a value really is.
/// </summary>
public sealed class DrawFrameView
{
    public static readonly Color BackgroundColor = Color.FromArgb(255, 32, 32, 36);
    public static readonly Color RegionColor = Color.FromArgb(255, 0, 220, 255);
    public static readonly Color HitboxColor = Color.FromArgb(255, 255, 0, 255);
    public static readonly Color SecondaryHitboxColor = Color.FromArgb(255, 255, 0, 0);
    public static readonly Color OriginColor = Color.FromArgb(255, 255, 230, 0);

    private static readonly Color CheckerLight = Color.FromArgb(255, 92, 92, 100);
    private static readonly Color CheckerDark = Color.FromArgb(255, 72, 72, 80);
    private const int FaintAlpha = 110;
    private const int HandleSize = 7;
    private const int CrossArm = 8;

    public void Execute(Graphics graphics, EditorState state, Image sheet, FrameView view)
    {
        graphics.Clear(BackgroundColor);
        if (state.Frames.Count == 0)
        {
            return;
        }

        var frame = state.Frames[state.FrameIndex];
        var region = frame.Region;
        var screenRegion = ScreenRect(view, region);
        DrawChecker(graphics, screenRegion, view.Scale);
        DrawPixels(graphics, sheet, region, screenRegion);

        graphics.SmoothingMode = SmoothingMode.None;
        graphics.PixelOffsetMode = PixelOffsetMode.None;
        if (state.Mode == EditMode.Region)
        {
            using var regionBrush = new SolidBrush(RegionColor);
            Outline(graphics, regionBrush, Rectangle.Inflate(screenRegion, 2, 2), 2);
        }

        DrawHitbox(graphics, view, region, frame.Hitbox, HitboxColor, state.Mode == EditMode.Hitbox);
        if (frame.SecondaryHitbox is { } secondary)
        {
            DrawHitbox(graphics, view, region, secondary, SecondaryHitboxColor, state.Mode == EditMode.SecondaryHitbox);
        }

        DrawOrigin(graphics, view, frame, state.Mode == EditMode.Origin);
    }

    private static void DrawChecker(Graphics graphics, Rectangle screenRegion, int scale)
    {
        using var light = new SolidBrush(CheckerLight);
        using var dark = new SolidBrush(CheckerDark);
        for (var y = 0; y * scale < screenRegion.Height; y++)
        {
            for (var x = 0; x * scale < screenRegion.Width; x++)
            {
                graphics.FillRectangle((x + y) % 2 == 0 ? light : dark, screenRegion.X + x * scale, screenRegion.Y + y * scale, scale, scale);
            }
        }
    }

    private static void DrawPixels(Graphics graphics, Image sheet, PixelRect region, Rectangle screenRegion)
    {
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        // Tiling stops the scaler sampling past the region's edge into whatever lies beyond it.
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        graphics.DrawImage(sheet, screenRegion, region.X, region.Y, region.Width, region.Height, GraphicsUnit.Pixel, attributes);
    }

    private static void DrawHitbox(Graphics graphics, FrameView view, PixelRect region, PixelRect box, Color color, bool editing)
    {
        var hitbox = ScreenRect(view, box with { X = region.X + box.X, Y = region.Y + box.Y });
        using var line = new SolidBrush(editing ? color : Color.FromArgb(FaintAlpha, color));
        if (editing)
        {
            using var fill = new SolidBrush(Color.FromArgb(48, color));
            graphics.FillRectangle(fill, hitbox);
        }

        // A 2 px line straddling each grid line: one pixel either side of it.
        Outline(graphics, line, hitbox with { X = hitbox.X - 1, Y = hitbox.Y - 1, Width = hitbox.Width + 2, Height = hitbox.Height + 2 }, 2);
        if (editing)
        {
            foreach (var corner in new[] { hitbox.Location, new Point(hitbox.Right, hitbox.Top), new Point(hitbox.Left, hitbox.Bottom), new Point(hitbox.Right, hitbox.Bottom) })
            {
                graphics.FillRectangle(line, corner.X - HandleSize / 2, corner.Y - HandleSize / 2, HandleSize, HandleSize);
            }
        }
    }

    private static void DrawOrigin(Graphics graphics, FrameView view, SpriteFrame frame, bool editing)
    {
        var x = view.ScreenX(frame.Region.X + frame.Origin.X);
        var y = view.ScreenY(frame.Region.Y + frame.Origin.Y);
        using var brush = new SolidBrush(editing ? OriginColor : Color.FromArgb(FaintAlpha, OriginColor));
        graphics.FillRectangle(brush, x - CrossArm, y - 1, CrossArm * 2, 2);
        graphics.FillRectangle(brush, x - 1, y - CrossArm, 2, CrossArm * 2);
        if (editing)
        {
            graphics.FillRectangle(brush, x - 3, y - 3, 6, 6);
        }
    }

    /// <summary>Fills a border <paramref name="thickness"/> pixels wide just inside <paramref name="outer"/>.</summary>
    private static void Outline(Graphics graphics, Brush brush, Rectangle outer, int thickness)
    {
        graphics.FillRectangle(brush, outer.X, outer.Y, outer.Width, thickness);
        graphics.FillRectangle(brush, outer.X, outer.Bottom - thickness, outer.Width, thickness);
        graphics.FillRectangle(brush, outer.X, outer.Y + thickness, thickness, outer.Height - 2 * thickness);
        graphics.FillRectangle(brush, outer.Right - thickness, outer.Y + thickness, thickness, outer.Height - 2 * thickness);
    }

    private static Rectangle ScreenRect(FrameView view, PixelRect sheet) =>
        new(view.ScreenX(sheet.X), view.ScreenY(sheet.Y), sheet.Width * view.Scale, sheet.Height * view.Scale);
}
