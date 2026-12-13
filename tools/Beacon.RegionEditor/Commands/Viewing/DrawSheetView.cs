namespace Beacon.RegionEditor.Commands.Viewing;

/// <summary>
/// Draws the sheet, each pixel a solid square over a checkerboard of the same squares, with every region outlined, the
/// selected one and any being created on top. Outlines sit just inside a region, so neighbours stay apart.
/// </summary>
public sealed class DrawSheetView
{
    public static readonly Color BackgroundColor = Color.FromArgb(alpha: 255, red: 32, green: 32, blue: 36);
    public static readonly Color RegionColor = Color.FromArgb(alpha: 255, red: 0, green: 140, blue: 165);
    public static readonly Color SelectedColor = Color.FromArgb(alpha: 255, red: 255, green: 230, blue: 0);
    public static readonly Color NewRegionColor = Color.FromArgb(alpha: 255, red: 255, green: 0, blue: 255);

    private static readonly Color CheckerLight = Color.FromArgb(alpha: 255, red: 92, green: 92, blue: 100);
    private static readonly Color CheckerDark = Color.FromArgb(alpha: 255, red: 72, green: 72, blue: 80);

    public void Execute(Graphics graphics, EditorState state, Image sheet, SheetView view)
    {
        graphics.Clear(BackgroundColor);
        var screen = ScreenRect(
            view,
            rect: new PixelRect(X: 0, Y: 0, Width: sheet.Width, Height: sheet.Height)
        );
        DrawChecker(graphics, screen, view.Scale);
        DrawPixels(graphics, sheet, screen);

        graphics.PixelOffsetMode = PixelOffsetMode.None;
        foreach (var region in state.Document.Regions)
        {
            Outline(graphics, color: RegionColor, rect: ScreenRect(view, rect: region.Rect), thickness: 1);
        }

        if (state.Selected is { } selected)
        {
            Outline(graphics, color: SelectedColor, rect: ScreenRect(view, rect: selected.Rect), thickness: 2);
        }

        if (state.NewRect is { } created)
        {
            Outline(graphics, color: NewRegionColor, rect: ScreenRect(view, rect: created), thickness: 2);
        }
    }

    private static void DrawChecker(Graphics graphics, Rectangle screen, int scale)
    {
        using var light = new SolidBrush(CheckerLight);
        using var dark = new SolidBrush(CheckerDark);
        for (var y = 0; y * scale < screen.Height; y++)
        {
            for (var x = 0; x * scale < screen.Width; x++)
            {
                graphics.FillRectangle(
                    brush: (x + y) % 2 == 0 ? light : dark,
                    x: screen.X + x * scale,
                    y: screen.Y + y * scale,
                    width: scale,
                    height: scale
                );
            }
        }
    }

    private static void DrawPixels(Graphics graphics, Image sheet, Rectangle screen)
    {
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        graphics.DrawImage(
            image: sheet,
            destRect: screen,
            srcX: 0,
            srcY: 0,
            srcWidth: sheet.Width,
            srcHeight: sheet.Height,
            srcUnit: GraphicsUnit.Pixel,
            imageAttr: attributes
        );
    }

    /// <summary>Fills a border <paramref name="thickness"/> pixels wide just inside <paramref name="rect"/>.</summary>
    private static void Outline(Graphics graphics, Color color, Rectangle rect, int thickness)
    {
        using var brush = new SolidBrush(color);
        graphics.FillRectangle(brush, rect.X, rect.Y, rect.Width, height: thickness);
        graphics.FillRectangle(brush, rect.X, y: rect.Bottom - thickness, rect.Width, height: thickness);
        graphics.FillRectangle(brush, rect.X, rect.Y, width: thickness, rect.Height);
        graphics.FillRectangle(brush, x: rect.Right - thickness, rect.Y, width: thickness, rect.Height);
    }

    private static Rectangle ScreenRect(SheetView view, PixelRect rect) =>
        new(
            view.ScreenX(rect.X),
            view.ScreenY(rect.Y),
            width: rect.Width * view.Scale,
            height: rect.Height * view.Scale
        );
}
