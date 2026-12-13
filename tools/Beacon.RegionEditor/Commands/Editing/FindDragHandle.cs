namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>
/// What a drag from a screen point would change, and on which region. The selected region's edges (within
/// <see cref="GrabDistance"/>) and inside come first; then the smallest region under the point, to move; otherwise a
/// new region, if the point is on the sheet.
/// </summary>
public sealed class FindDragHandle
{
    /// <summary>How far from an edge, in screen pixels, the mouse still grabs it.</summary>
    public const int GrabDistance = 6;

    public (DragHandle Handle, int Index) Execute(EditorState state, SheetView view, Point screen)
    {
        if (state.Selected is { } selected)
        {
            var rect = ScreenRect(view, sheet: selected.Rect);
            var handle = Edge(region: rect, p: screen);
            if (handle == DragHandle.None && rect.Contains(screen))
            {
                handle = DragHandle.Move;
            }

            if (handle != DragHandle.None)
            {
                return (handle, state.SelectedIndex);
            }
        }

        var under = state.Document.Regions
            .Select((region, index) => (region.Rect, Index: index))
            .Where(region => ScreenRect(view, sheet: region.Rect).Contains(screen))
            .OrderBy(region => region.Rect.Width * region.Rect.Height)
            .ToList();
        if (under.Count > 0)
        {
            return (DragHandle.Move, under[0].Index);
        }

        var sheet = new PixelRect(X: 0, Y: 0, Width: state.ImageSize.Width, Height: state.ImageSize.Height);
        return (ScreenRect(view, sheet).Contains(screen) ? DragHandle.NewRegion : DragHandle.None, -1);
    }

    private static DragHandle Edge(Rectangle region, Point p)
    {
        var alongX = p.X >= region.Left - GrabDistance && p.X <= region.Right + GrabDistance;
        var alongY = p.Y >= region.Top - GrabDistance && p.Y <= region.Bottom + GrabDistance;
        (DragHandle Handle, int Distance)[] edges =
        [
            (DragHandle.Left, alongY ? Math.Abs(p.X - region.Left) : int.MaxValue),
            (DragHandle.Right, alongY ? Math.Abs(p.X - region.Right) : int.MaxValue),
            (DragHandle.Top, alongX ? Math.Abs(p.Y - region.Top) : int.MaxValue),
            (DragHandle.Bottom, alongX ? Math.Abs(p.Y - region.Bottom) : int.MaxValue),
        ];
        var nearest = edges.MinBy(edge => edge.Distance);
        return nearest.Distance <= GrabDistance ? nearest.Handle : DragHandle.None;
    }

    private static Rectangle ScreenRect(SheetView view, PixelRect sheet) =>
        new(
            view.ScreenX(sheet.X),
            view.ScreenY(sheet.Y),
            width: sheet.Width * view.Scale,
            height: sheet.Height * view.Scale
        );
}
