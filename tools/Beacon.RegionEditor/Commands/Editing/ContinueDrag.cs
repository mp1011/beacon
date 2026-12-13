namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>
/// Applies the drag in progress for the mouse's position, measured from where it began and snapped to the pixel grid.
/// Regions stay inside the image and at least 1 px each way. A new region is the rectangle dragged out, once it has an
/// area.
/// </summary>
public sealed class ContinueDrag
{
    public void Execute(EditorState state, Point screen)
    {
        if (state.Drag is not { } drag)
        {
            return;
        }

        var x = drag.View.SheetX(screen.X);
        var y = drag.View.SheetY(screen.Y);
        if (drag.Handle == DragHandle.NewRegion)
        {
            state.NewRect = NewRect(drag, x, y, image: state.ImageSize);
            return;
        }

        if (state.Selected is not { } selected)
        {
            return;
        }

        var rect = Edit(drag, dx: Snap(x - drag.StartX), dy: Snap(y - drag.StartY), image: state.ImageSize);
        if (rect != selected.Rect)
        {
            state.Document.Regions[state.SelectedIndex] = selected with { Rect = rect };
            state.Dirty = true;
        }
    }

    private static PixelRect Edit(DragState drag, int dx, int dy, Size image)
    {
        var start = drag.StartRect;
        var right = start.X + start.Width;
        var bottom = start.Y + start.Height;
        switch (drag.Handle)
        {
            case DragHandle.Move:
                return start with
                {
                    X = Math.Clamp(value: start.X + dx, min: 0, max: Math.Max(0, image.Width - start.Width)),
                    Y = Math.Clamp(value: start.Y + dy, min: 0, max: Math.Max(0, image.Height - start.Height)),
                };
            case DragHandle.Left:
                var left = Math.Clamp(value: start.X + dx, min: 0, max: right - 1);
                return start with { X = left, Width = right - left };
            case DragHandle.Top:
                var top = Math.Clamp(value: start.Y + dy, min: 0, max: bottom - 1);
                return start with { Y = top, Height = bottom - top };
            case DragHandle.Right:
                return start with { Width = Math.Max(1, Math.Min(right + dx, image.Width) - start.X) };
            case DragHandle.Bottom:
                return start with { Height = Math.Max(1, Math.Min(bottom + dy, image.Height) - start.Y) };
            default:
                return start;
        }
    }

    private static PixelRect? NewRect(DragState drag, double x, double y, Size image)
    {
        var x1 = Math.Clamp(value: Snap(drag.StartX), min: 0, max: image.Width);
        var y1 = Math.Clamp(value: Snap(drag.StartY), min: 0, max: image.Height);
        var x2 = Math.Clamp(value: Snap(x), min: 0, max: image.Width);
        var y2 = Math.Clamp(value: Snap(y), min: 0, max: image.Height);
        return x1 == x2 || y1 == y2
            ? null
            : new PixelRect(
                X: Math.Min(x1, x2),
                Y: Math.Min(y1, y2),
                Width: Math.Abs(x2 - x1),
                Height: Math.Abs(y2 - y1)
            );
    }

    /// <summary>Points sit on grid lines, so a position rounds to the nearest one.</summary>
    private static int Snap(double value) => (int)Math.Floor(value + 0.5);
}
