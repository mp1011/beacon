namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Shows the mask of the Secondary Region being edited: each masked tile in view, purple. Draws nothing unless
/// <see cref="EditorState.MaskRegion"/> is set.
/// </summary>
public sealed class DrawSecondaryMask
{
    private static readonly Color Purple = Color.FromArgb(alpha: 150, red: 150, green: 60, blue: 200);

    public void Execute(Graphics graphics, Size canvas, EditorState state, WorldView view)
    {
        if (state.MaskRegion is not { } region)
        {
            return;
        }

        var left = (int)Math.Floor(view.WorldX(0));
        var right = (int)Math.Ceiling(view.WorldX(canvas.Width));
        var top = (int)Math.Floor(view.WorldY(0));
        var bottom = (int)Math.Ceiling(view.WorldY(canvas.Height));
        using var brush = new SolidBrush(Purple);
        FillOutside(graphics, brush, view, bounds: region.Bounds, canvas);

        if (!state.SecondaryMasks.TryGetValue(key: region.Name, value: out var masked))
        {
            return;
        }

        foreach (var tile in masked)
        {
            if (tile.X < left || tile.X >= right || tile.Y < top || tile.Y >= bottom)
            {
                continue;
            }

            graphics.FillRectangle(
                brush,
                rect: Rectangle.FromLTRB(
                    left: (int)Math.Round(view.ScreenX(tile.X)),
                    top: (int)Math.Round(view.ScreenY(tile.Y)),
                    right: (int)Math.Round(view.ScreenX(tile.X + 1)),
                    bottom: (int)Math.Round(view.ScreenY(tile.Y + 1))
                )
            );
        }
    }

    /// <summary>Fills the canvas outside the region's bounds: tiles there are always masked.</summary>
    private static void FillOutside(Graphics graphics, Brush brush, WorldView view, Rectangle bounds, Size canvas)
    {
        var inside = Rectangle.FromLTRB(
            left: (int)Math.Round(view.ScreenX(bounds.Left)),
            top: (int)Math.Round(view.ScreenY(bounds.Top)),
            right: (int)Math.Round(view.ScreenX(bounds.Right)),
            bottom: (int)Math.Round(view.ScreenY(bounds.Bottom))
        );
        var all = new Rectangle(location: Point.Empty, size: canvas);
        using var outside = new Region(rect: all);
        outside.Exclude(inside);
        graphics.FillRegion(brush, region: outside);
    }
}
