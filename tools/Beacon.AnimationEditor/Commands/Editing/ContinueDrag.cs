namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>
/// Applies the drag in progress for the mouse's current position, measured from where the drag began and snapped to
/// the pixel grid. Region edges stay inside the image and at least 1 px apart; moving the left or top edge keeps the
/// hitbox and origin over the same sheet pixels. Hitbox corners stay at least 1 px apart.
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
                MoveRegionEdge(start, drag.Handle, dx, dy, state.ImageSize),
            DragHandle.HitboxMove => start with { Hitbox = start.Hitbox with { X = start.Hitbox.X + dx, Y = start.Hitbox.Y + dy } },
            DragHandle.Origin => start with { Origin = new PixelPoint(Snap(x) - start.Region.X, Snap(y) - start.Region.Y) },
            DragHandle.None => start,
            _ => start with { Hitbox = MoveHitboxCorner(start.Hitbox, drag.Handle, dx, dy) },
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
                var left = Clamp(region.X + dx, 0, right - 1);
                var shiftX = left - region.X;
                return start with
                {
                    Region = region with { X = left, Width = right - left },
                    Hitbox = start.Hitbox with { X = start.Hitbox.X - shiftX },
                    Origin = start.Origin with { X = start.Origin.X - shiftX },
                };
            case DragHandle.RegionTop:
                var top = Clamp(region.Y + dy, 0, bottom - 1);
                var shiftY = top - region.Y;
                return start with
                {
                    Region = region with { Y = top, Height = bottom - top },
                    Hitbox = start.Hitbox with { Y = start.Hitbox.Y - shiftY },
                    Origin = start.Origin with { Y = start.Origin.Y - shiftY },
                };
            case DragHandle.RegionRight:
                return start with { Region = region with { Width = Clamp(right + dx, region.X + 1, image.Width) - region.X } };
            default:
                return start with { Region = region with { Height = Clamp(bottom + dy, region.Y + 1, image.Height) - region.Y } };
        }
    }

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

        return new PixelRect(left, top, right - left, bottom - top);
    }

    /// <summary>Points sit on grid lines, so a position rounds to the nearest one (halves round up on both sides of 0).</summary>
    private static int Snap(double value) => (int)Math.Floor(value + 0.5);

    /// <summary>Like <see cref="Math.Clamp(int, int, int)"/>, but a <paramref name="max"/> below <paramref name="min"/> gives <paramref name="min"/>.</summary>
    private static int Clamp(int value, int min, int max) => Math.Max(min, Math.Min(value, Math.Max(min, max)));
}
