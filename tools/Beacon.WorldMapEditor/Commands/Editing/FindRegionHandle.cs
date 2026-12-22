namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// What a drag from a screen point would change, and on which region. The selected region's corners come first (within
/// <see cref="GrabDistance"/>); then the region under the point, to move; otherwise a new region, if the point is on the
/// world. In Object Placement mode, whose map does not edit regions, nothing.
/// </summary>
public sealed class FindRegionHandle
{
    /// <summary>How far from a corner, in screen pixels, the mouse still grabs it.</summary>
    public const int GrabDistance = 6;

    public (RegionDragHandle Handle, int Index) Execute(EditorState state, WorldView view, Point screen)
    {
        if (state.Mode == EditorMode.ObjectPlacement)
        {
            return (RegionDragHandle.None, -1);
        }

        var regions = state.ActiveRegions;
        var selected = state.ActiveSelected;
        if (selected >= 0 && selected < regions.Count)
        {
            var corner = Corner(view, bounds: regions[selected].Bounds, screen);
            if (corner != RegionDragHandle.None)
            {
                return (corner, selected);
            }
        }

        var x = view.WorldX(screen.X);
        var y = view.WorldY(screen.Y);
        // The last, drawn on top.
        var under = regions.FindLastIndex(region =>
            x >= region.Bounds.Left && x < region.Bounds.Right && y >= region.Bounds.Top && y < region.Bounds.Bottom);
        if (under >= 0)
        {
            return (RegionDragHandle.Move, under);
        }

        var onWorld = state.World is { } world && x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY;
        return (onWorld ? RegionDragHandle.NewRegion : RegionDragHandle.None, -1);
    }

    private static RegionDragHandle Corner(WorldView view, Rectangle bounds, Point screen)
    {
        var left = view.ScreenX(bounds.Left);
        var right = view.ScreenX(bounds.Right);
        var top = view.ScreenY(bounds.Top);
        var bottom = view.ScreenY(bounds.Bottom);

        // Inside a region that is small on the screen the corners reach less, leaving its middle for moving.
        var inside = screen.X > left && screen.X < right && screen.Y > top && screen.Y < bottom;
        var reach = inside ? Math.Min(GrabDistance, Math.Min(right - left, bottom - top) / 4) : GrabDistance;

        var toLeft = Math.Abs(screen.X - left) <= Math.Abs(screen.X - right);
        var toTop = Math.Abs(screen.Y - top) <= Math.Abs(screen.Y - bottom);
        var distance = Math.Max(
            Math.Abs(screen.X - (toLeft ? left : right)),
            Math.Abs(screen.Y - (toTop ? top : bottom))
        );
        if (distance > reach)
        {
            return RegionDragHandle.None;
        }

        return toTop
            ? toLeft ? RegionDragHandle.TopLeft : RegionDragHandle.TopRight
            : toLeft ? RegionDragHandle.BottomLeft : RegionDragHandle.BottomRight;
    }
}
