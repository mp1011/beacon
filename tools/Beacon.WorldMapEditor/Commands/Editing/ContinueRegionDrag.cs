namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Applies the drag in progress for the mouse's position, in whole tiles. A new or resized region's sides are kept
/// within the size limits of its kind. A move or resize into an overlap (not allowed for Secondary Regions) leaves the region at its last valid bounds and shows the
/// refused ones as a ghost; a new region is only a ghost until it is named.
/// </summary>
public sealed class ContinueRegionDrag(CheckWorldRegionPlacement checkPlacement)
{
    /// <summary>A press that travels less than this, in screen pixels, is a click.</summary>
    public const int ClickDistance = 4;

    public void Execute(EditorState state, WorldView view, Point screen)
    {
        if (state.Drag is not { } drag)
        {
            return;
        }

        if (!drag.Moved)
        {
            var travel = new Size(width: screen.X - drag.StartScreen.X, height: screen.Y - drag.StartScreen.Y);
            if (Math.Abs(travel.Width) < ClickDistance && Math.Abs(travel.Height) < ClickDistance)
            {
                return;
            }

            drag = drag with { Moved = true };
            state.Drag = drag;
        }

        var x = view.WorldX(screen.X);
        var y = view.WorldY(screen.Y);
        if (drag.Handle == RegionDragHandle.NewRegion)
        {
            DrawNew(state, drag, x, y);
        }
        else
        {
            Edit(state, drag, dx: Snap(x - drag.StartX), dy: Snap(y - drag.StartY));
        }
    }

    private void DrawNew(EditorState state, RegionDrag drag, double x, double y)
    {
        var anchorX = Snap(drag.StartX);
        var anchorY = Snap(drag.StartY);
        var endX = Snap(x);
        var endY = Snap(y);
        var bounds = FromCorner(
            anchorX,
            anchorY,
            directionX: endX < anchorX ? -1 : 1,
            directionY: endY < anchorY ? -1 : 1,
            width: Math.Abs(endX - anchorX),
            height: Math.Abs(endY - anchorY),
            secondary: IsSecondary(state)
        );
        var valid = Placement(state, bounds, index: -1) is null;
        state.Ghost = new RegionGhost(bounds, valid);
    }

    private void Edit(EditorState state, RegionDrag drag, int dx, int dy)
    {
        var regions = state.ActiveRegions;
        var index = state.ActiveSelected;
        if (index < 0 || index >= regions.Count)
        {
            return;
        }

        var bounds = Dragged(drag, dx, dy, secondary: IsSecondary(state));
        if (Placement(state, bounds, index) is not null)
        {
            state.Ghost = new RegionGhost(bounds, Valid: false);
            return;
        }

        state.Ghost = null;
        if (bounds != regions[index].Bounds)
        {
            regions[index] = regions[index] with { Bounds = bounds };
            state.Dirty = true;
        }
    }

    private string? Placement(EditorState state, Rectangle bounds, int index) =>
        checkPlacement.Execute(
            state.ActiveRegions,
            bounds,
            index,
            secondary: IsSecondary(state)
        );

    private static bool IsSecondary(EditorState state) => state.Mode == EditorMode.SecondaryRegions;

    /// <summary>Where the drag puts the region it began on. A corner is resized against the opposite one.</summary>
    private static Rectangle Dragged(RegionDrag drag, int dx, int dy, bool secondary)
    {
        var start = drag.Start;
        if (drag.Handle == RegionDragHandle.Move)
        {
            return new Rectangle(x: start.X + dx, y: start.Y + dy, start.Width, start.Height);
        }

        var isLeft = drag.Handle is RegionDragHandle.TopLeft or RegionDragHandle.BottomLeft;
        var isTop = drag.Handle is RegionDragHandle.TopLeft or RegionDragHandle.TopRight;
        return FromCorner(
            anchorX: isLeft ? start.Right : start.Left,
            anchorY: isTop ? start.Bottom : start.Top,
            directionX: isLeft ? -1 : 1,
            directionY: isTop ? -1 : 1,
            width: start.Width + (isLeft ? -dx : dx),
            height: start.Height + (isTop ? -dy : dy),
            secondary: secondary
        );
    }

    /// <summary>The rectangle reaching from a fixed corner in the given directions, its sides within the limits.</summary>
    private static Rectangle FromCorner(
        int anchorX,
        int anchorY,
        int directionX,
        int directionY,
        int width,
        int height,
        bool secondary)
    {
        var min = secondary ? 1 : TileRegion.MinSize;
        var max = secondary ? CheckWorldRegionPlacement.MaxSecondarySize : TileRegion.MaxSize;
        width = Math.Clamp(value: width, min: min, max: max);
        height = Math.Clamp(value: height, min: min, max: max);
        return new Rectangle(
            x: directionX < 0 ? anchorX - width : anchorX,
            y: directionY < 0 ? anchorY - height : anchorY,
            width: width,
            height: height
        );
    }

    /// <summary>Points sit on grid lines, so a position rounds to the nearest one.</summary>
    private static int Snap(double value) => (int)Math.Floor(value + 0.5);
}
