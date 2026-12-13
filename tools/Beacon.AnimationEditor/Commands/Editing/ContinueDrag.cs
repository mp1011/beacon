namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>
/// Applies the drag in progress for the mouse's current position, measured from where the drag began and snapped to
/// the pixel grid. Region edges stay inside the image and at least 1 px apart; moving the left or top edge keeps the
/// hitboxes and origin over the same sheet pixels. Hitbox corners stay at least 1 px apart. In the DamageHitbox and
/// WeakspotHitbox modes the hitbox handles change that box, and a new one is the rectangle dragged out, once it has an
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
        var dx = Snap(x - drag.StartX);
        var dy = Snap(y - drag.StartY);
        var start = drag.StartFrame;
        var edited = drag.Handle switch
        {
            DragHandle.RegionLeft or DragHandle.RegionTop or DragHandle.RegionRight or DragHandle.RegionBottom =>
                MoveRegionEdge(start, edge: drag.Handle, dx, dy, state.ImageSize),
            DragHandle.Origin => start with { Origin = new PixelPoint(
                X: Snap(x) - start.Region.X,
                Y: Snap(y) - start.Region.Y
            ) },
            DragHandle.None => start,
            DragHandle.NewHitbox => start.WithOptionalHitbox(
                state.Mode,
                box: NewHitbox(start.Region, x1: Snap(drag.StartX), y1: Snap(drag.StartY), x2: Snap(x), y2: Snap(y))
            ),
            _ when start.OptionalHitbox(state.Mode) is { } optional =>
                start.WithOptionalHitbox(state.Mode, box: EditHitbox(hitbox: optional, drag.Handle, dx, dy)),
            _ => start with { Hitbox = EditHitbox(start.Hitbox, drag.Handle, dx, dy) },
        };

        if (edited != state.Frames[state.FrameIndex])
        {
            state.Frames[state.FrameIndex] = edited;
            state.Dirty = true;
        }
    }

    private static SpriteFrame MoveRegionEdge(SpriteFrame start, DragHandle edge, int dx, int dy, Size image)
    {
        var region = start.Region;
        var right = region.X + region.Width;
        var bottom = region.Y + region.Height;
        switch (edge)
        {
            case DragHandle.RegionLeft:
                var left = Clamp(value: region.X + dx, min: 0, max: right - 1);
                var shiftX = left - region.X;
                return start with
                {
                    Region = region with { X = left, Width = right - left },
                    Hitbox = start.Hitbox with { X = start.Hitbox.X - shiftX },
                    DamageHitbox = Shift(box: start.DamageHitbox, dx: -shiftX, dy: 0),
                    WeakspotHitbox = Shift(box: start.WeakspotHitbox, dx: -shiftX, dy: 0),
                    Origin = start.Origin with { X = start.Origin.X - shiftX },
                };
            case DragHandle.RegionTop:
                var top = Clamp(value: region.Y + dy, min: 0, max: bottom - 1);
                var shiftY = top - region.Y;
                return start with
                {
                    Region = region with { Y = top, Height = bottom - top },
                    Hitbox = start.Hitbox with { Y = start.Hitbox.Y - shiftY },
                    DamageHitbox = Shift(box: start.DamageHitbox, dx: 0, dy: -shiftY),
                    WeakspotHitbox = Shift(box: start.WeakspotHitbox, dx: 0, dy: -shiftY),
                    Origin = start.Origin with { Y = start.Origin.Y - shiftY },
                };
            case DragHandle.RegionRight:
                return start with { Region = region with { Width = Clamp(
                    value: right + dx,
                    min: region.X + 1,
                    max: image.Width
                ) - region.X } };
            default:
                return start with { Region = region with { Height = Clamp(
                    value: bottom + dy,
                    min: region.Y + 1,
                    max: image.Height
                ) - region.Y } };
        }
    }

    private static PixelRect? Shift(PixelRect? box, int dx, int dy) =>
        box is { } present ? present with { X = present.X + dx, Y = present.Y + dy } : null;

    private static PixelRect EditHitbox(PixelRect hitbox, DragHandle handle, int dx, int dy) =>
        handle == DragHandle.HitboxMove
            ? hitbox with { X = hitbox.X + dx, Y = hitbox.Y + dy }
            : MoveHitboxCorner(hitbox, corner: handle, dx, dy);

    /// <summary>The region-relative rectangle between two sheet points, or null while it has no area.</summary>
    private static PixelRect? NewHitbox(PixelRect region, int x1, int y1, int x2, int y2) =>
        x1 == x2 || y1 == y2
            ? null
            : new PixelRect(
                X: Math.Min(x1, x2) - region.X,
                Y: Math.Min(y1, y2) - region.Y,
                Width: Math.Abs(x2 - x1),
                Height: Math.Abs(y2 - y1)
            );

    private static PixelRect MoveHitboxCorner(PixelRect hitbox, DragHandle corner, int dx, int dy)
    {
        var left = hitbox.X;
        var top = hitbox.Y;
        var right = hitbox.X + hitbox.Width;
        var bottom = hitbox.Y + hitbox.Height;
        if (corner is DragHandle.HitboxTopLeft or DragHandle.HitboxBottomLeft)
        {
            left = Math.Min(left + dx, right - 1);
        }
        else
        {
            right = Math.Max(right + dx, left + 1);
        }

        if (corner is DragHandle.HitboxTopLeft or DragHandle.HitboxTopRight)
        {
            top = Math.Min(top + dy, bottom - 1);
        }
        else
        {
            bottom = Math.Max(bottom + dy, top + 1);
        }

        return new PixelRect(X: left, Y: top, Width: right - left, Height: bottom - top);
    }

    /// <summary>Points sit on grid lines, so a position rounds to the nearest one (halves round up on both sides of 0).</summary>
    private static int Snap(double value) => (int)Math.Floor(value + 0.5);

    /// <summary>Like <see cref="Math.Clamp(int, int, int)"/>, but a <paramref name="max"/> below <paramref name="min"/> gives <paramref name="min"/>.</summary>
    private static int Clamp(int value, int min, int max) => Math.Max(min, Math.Min(value, Math.Max(min, max)));
}
