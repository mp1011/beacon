namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws each region's outline and name over the map (Secondary Regions dashed and light blue), the selected one with corner handles, and the ghost of a drag.
/// </summary>
public sealed class DrawWorldRegions
{
    private const int HandleSize = 8;

    public static readonly Color OutlineColor = Color.FromArgb(alpha: 255, red: 255, green: 255, blue: 255);
    public static readonly Color SelectedColor = Color.FromArgb(alpha: 255, red: 255, green: 200, blue: 0);
    public static readonly Color SecondaryColor = Color.FromArgb(alpha: 255, red: 90, green: 200, blue: 255);
    public static readonly Color ValidColor = Color.FromArgb(alpha: 255, red: 0, green: 200, blue: 80);
    public static readonly Color InvalidColor = Color.FromArgb(alpha: 255, red: 230, green: 30, blue: 30);

    public void Execute(Graphics graphics, EditorState state, WorldView view)
    {
        // The map is drawn offset by half a pixel, which would blur lines.
        graphics.PixelOffsetMode = PixelOffsetMode.Default;
        var secondary = state.Mode == EditorMode.SecondaryRegions;
        for (var i = 0; i < state.Regions.Count; i++)
        {
            DrawRegion(
                graphics,
                view,
                region: state.Regions[i],
                selected: !secondary && i == state.SelectedRegion,
                dashed: false
            );
        }

        for (var i = 0; i < state.SecondaryRegions.Count; i++)
        {
            DrawRegion(
                graphics,
                view,
                region: state.SecondaryRegions[i],
                selected: secondary && i == state.SelectedSecondary,
                dashed: true
            );
        }

        if (state.Ghost is { } ghost)
        {
            var color = ghost.Valid ? ValidColor : InvalidColor;
            var screen = ScreenRect(view, tiles: ghost.Bounds);
            using var fill = new SolidBrush(Color.FromArgb(alpha: 60, baseColor: color));
            using var pen = new Pen(color, width: 2);
            graphics.FillRectangle(brush: fill, rect: screen);
            graphics.DrawRectangle(pen, rect: screen);
        }
    }

    private static void DrawRegion(Graphics graphics, WorldView view, WorldRegion region, bool selected, bool dashed)
    {
        var color = selected ? SelectedColor : dashed ? SecondaryColor : OutlineColor;
        var screen = ScreenRect(view, tiles: region.Bounds);
        using var pen = new Pen(color, width: 2) { DashStyle = dashed ? DashStyle.Dash : DashStyle.Solid };
        graphics.DrawRectangle(pen, rect: screen);

        // Backed, to be readable over sky, ground and water alike.
        var font = SystemFonts.DefaultFont;
        var size = graphics.MeasureString(text: region.Name, font);
        using var backing = new SolidBrush(Color.FromArgb(alpha: 170, red: 0, green: 0, blue: 0));
        using var text = new SolidBrush(color);
        graphics.FillRectangle(
            brush: backing,
            x: screen.X + 2,
            y: screen.Y + 2,
            width: size.Width,
            height: size.Height
        );
        graphics.DrawString(s: region.Name, font, brush: text, x: screen.X + 2, y: screen.Y + 2);

        if (selected)
        {
            using var handle = new SolidBrush(SelectedColor);
            foreach (var x in new[] { screen.Left, screen.Right })
            {
                foreach (var y in new[] { screen.Top, screen.Bottom })
                {
                    graphics.FillRectangle(
                        brush: handle,
                        x: x - HandleSize / 2,
                        y: y - HandleSize / 2,
                        width: HandleSize,
                        height: HandleSize
                    );
                }
            }
        }
    }

    private static Rectangle ScreenRect(WorldView view, Rectangle tiles) =>
        Rectangle.FromLTRB(
            left: (int)Math.Round(view.ScreenX(tiles.Left)),
            top: (int)Math.Round(view.ScreenY(tiles.Top)),
            right: (int)Math.Round(view.ScreenX(tiles.Right)),
            bottom: (int)Math.Round(view.ScreenY(tiles.Bottom))
        );
}
