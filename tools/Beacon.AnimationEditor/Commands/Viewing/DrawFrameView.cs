namespace Beacon.AnimationEditor.Commands.Viewing;

/// <summary>
/// Draws the current frame's region, each sheet pixel a solid square (nearest neighbour, no smoothing), over a
/// checkerboard of the same squares so transparent pixels show the grid. On top: the region's border in Region mode,
/// the hitbox, the damage (red) and weakspot (green) hitboxes if any and the origin, full colour when being edited and
/// faint otherwise. Lines straddle the grid lines they mark, so they show where a value really is.
/// </summary>
public sealed class DrawFrameView
{
    public static readonly Color BackgroundColor = Color.FromArgb(alpha: 255, red: 32, green: 32, blue: 36);
    public static readonly Color RegionColor = Color.FromArgb(alpha: 255, red: 0, green: 220, blue: 255);
    public static readonly Color HitboxColor = Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255);
    public static readonly Color DamageHitboxColor = Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 0);
    public static readonly Color WeakspotHitboxColor = Color.FromArgb(alpha: 255, red: 0, green: 255, blue: 0);
    public static readonly Color OriginColor = Color.FromArgb(alpha: 255, red: 255, green: 230, blue: 0);

    private static readonly Color CheckerLight = Color.FromArgb(alpha: 255, red: 92, green: 92, blue: 100);
    private static readonly Color CheckerDark = Color.FromArgb(alpha: 255, red: 72, green: 72, blue: 80);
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
        var screenRegion = ScreenRect(view, sheet: region);
        DrawChecker(graphics, screenRegion, view.Scale);
        DrawPixels(graphics, sheet, region, screenRegion);

        graphics.SmoothingMode = SmoothingMode.None;
        graphics.PixelOffsetMode = PixelOffsetMode.None;
        if (state.Mode == EditMode.Region)
        {
            using var regionBrush = new SolidBrush(RegionColor);
            Outline(graphics, regionBrush, outer: Rectangle.Inflate(rect: screenRegion, x: 2, y: 2), thickness: 2);
        }

        DrawHitbox(graphics, view, region, box: frame.Hitbox, HitboxColor, editing: state.Mode == EditMode.Hitbox);
        if (frame.DamageHitbox is { } damage)
        {
            DrawHitbox(
                graphics,
                view,
                region,
                box: damage,
                DamageHitboxColor,
                editing: state.Mode == EditMode.DamageHitbox
            );
        }

        if (frame.WeakspotHitbox is { } weakspot)
        {
            DrawHitbox(
                graphics,
                view,
                region,
                box: weakspot,
                WeakspotHitboxColor,
                editing: state.Mode == EditMode.WeakspotHitbox
            );
        }

        DrawOrigin(graphics, view, frame, editing: state.Mode == EditMode.Origin);
    }

    private static void DrawChecker(Graphics graphics, Rectangle screenRegion, int scale)
    {
        using var light = new SolidBrush(CheckerLight);
        using var dark = new SolidBrush(CheckerDark);
        for (var y = 0; y * scale < screenRegion.Height; y++)
        {
            for (var x = 0; x * scale < screenRegion.Width; x++)
            {
                graphics.FillRectangle(
                    brush: (x + y) % 2 == 0 ? light : dark,
                    x: screenRegion.X + x * scale,
                    y: screenRegion.Y + y * scale,
                    width: scale,
                    height: scale
                );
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
        graphics.DrawImage(
            image: sheet,
            destRect: screenRegion,
            srcX: region.X,
            srcY: region.Y,
            srcWidth: region.Width,
            srcHeight: region.Height,
            srcUnit: GraphicsUnit.Pixel,
            imageAttr: attributes
        );
    }

    private static void DrawHitbox(Graphics graphics, FrameView view, PixelRect region, PixelRect box, Color color, bool editing)
    {
        var hitbox = ScreenRect(view, sheet: box with { X = region.X + box.X, Y = region.Y + box.Y });
        using var line = new SolidBrush(editing ? color : Color.FromArgb(FaintAlpha, baseColor: color));
        if (editing)
        {
            using var fill = new SolidBrush(Color.FromArgb(alpha: 48, baseColor: color));
            graphics.FillRectangle(brush: fill, rect: hitbox);
        }

        // A 2 px line straddling each grid line: one pixel either side of it.
        Outline(
            graphics,
            brush: line,
            outer: hitbox with { X = hitbox.X - 1, Y = hitbox.Y - 1, Width = hitbox.Width + 2, Height = hitbox.Height + 2 },
            thickness: 2
        );
        if (editing)
        {
            var corners = new[]
            {
                hitbox.Location,
                new Point(x: hitbox.Right, y: hitbox.Top),
                new Point(x: hitbox.Left, y: hitbox.Bottom),
                new Point(x: hitbox.Right, y: hitbox.Bottom),
            };
            foreach (var corner in corners)
            {
                graphics.FillRectangle(
                    brush: line,
                    x: corner.X - HandleSize / 2,
                    y: corner.Y - HandleSize / 2,
                    width: HandleSize,
                    height: HandleSize
                );
            }
        }
    }

    private static void DrawOrigin(Graphics graphics, FrameView view, SpriteFrame frame, bool editing)
    {
        var x = view.ScreenX(frame.Region.X + frame.Origin.X);
        var y = view.ScreenY(frame.Region.Y + frame.Origin.Y);
        using var brush = new SolidBrush(editing ? OriginColor : Color.FromArgb(FaintAlpha, baseColor: OriginColor));
        graphics.FillRectangle(brush, x: x - CrossArm, y: y - 1, width: CrossArm * 2, height: 2);
        graphics.FillRectangle(brush, x: x - 1, y: y - CrossArm, width: 2, height: CrossArm * 2);
        if (editing)
        {
            graphics.FillRectangle(brush, x: x - 3, y: y - 3, width: 6, height: 6);
        }
    }

    /// <summary>Fills a border <paramref name="thickness"/> pixels wide just inside <paramref name="outer"/>.</summary>
    private static void Outline(Graphics graphics, Brush brush, Rectangle outer, int thickness)
    {
        graphics.FillRectangle(brush, outer.X, outer.Y, outer.Width, height: thickness);
        graphics.FillRectangle(brush, outer.X, y: outer.Bottom - thickness, outer.Width, height: thickness);
        graphics.FillRectangle(
            brush,
            outer.X,
            y: outer.Y + thickness,
            width: thickness,
            height: outer.Height - 2 * thickness
        );
        graphics.FillRectangle(
            brush,
            x: outer.Right - thickness,
            y: outer.Y + thickness,
            width: thickness,
            height: outer.Height - 2 * thickness
        );
    }

    private static Rectangle ScreenRect(FrameView view, PixelRect sheet) =>
        new(
            view.ScreenX(sheet.X),
            view.ScreenY(sheet.Y),
            width: sheet.Width * view.Scale,
            height: sheet.Height * view.Scale
        );
}
