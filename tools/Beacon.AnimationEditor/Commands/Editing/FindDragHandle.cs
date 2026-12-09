namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>
/// The handle under a screen point in the current edit mode, or None: in Region mode the nearest region edge within
/// <see cref="GrabDistance"/>; in Hitbox mode a corner within it, else the hitbox's body; in SecondaryHitbox mode the same
/// for the secondary hitbox, or a new one anywhere if the frame has none; in Origin mode anywhere.
/// </summary>
public sealed class FindDragHandle
{
    /// <summary>How far from an edge or corner, in screen pixels, the mouse still grabs it.</summary>
    public const int GrabDistance = 6;

    public DragHandle Execute(EditorState state, FrameView view, Point screen)
    {
        if (state.Animating || state.Frames.Count == 0)
        {
            return DragHandle.None;
        }

        var frame = state.Frames[state.FrameIndex];
        return state.Mode switch
        {
            EditMode.Region => RegionEdge(ScreenRect(view, frame.Region), screen),
            EditMode.Hitbox => HitboxPart(ScreenRect(view, InSheet(frame, frame.Hitbox)), screen),
            EditMode.SecondaryHitbox => frame.SecondaryHitbox is { } secondary
                ? HitboxPart(ScreenRect(view, InSheet(frame, secondary)), screen)
                : DragHandle.NewHitbox,
            EditMode.Origin => DragHandle.Origin,
            _ => DragHandle.None,
        };
    }

    private static DragHandle RegionEdge(Rectangle region, Point p)
    {
        var alongX = p.X >= region.Left - GrabDistance && p.X <= region.Right + GrabDistance;
        var alongY = p.Y >= region.Top - GrabDistance && p.Y <= region.Bottom + GrabDistance;
        (DragHandle Handle, int Distance)[] edges =
        [
            (DragHandle.RegionLeft, alongY ? Math.Abs(p.X - region.Left) : int.MaxValue),
            (DragHandle.RegionRight, alongY ? Math.Abs(p.X - region.Right) : int.MaxValue),
            (DragHandle.RegionTop, alongX ? Math.Abs(p.Y - region.Top) : int.MaxValue),
            (DragHandle.RegionBottom, alongX ? Math.Abs(p.Y - region.Bottom) : int.MaxValue),
        ];
        var nearest = edges.MinBy(edge => edge.Distance);
        return nearest.Distance <= GrabDistance ? nearest.Handle : DragHandle.None;
    }

    private static DragHandle HitboxPart(Rectangle hitbox, Point p)
    {
        (DragHandle Handle, Point Corner)[] corners =
        [
            (DragHandle.HitboxTopLeft, new Point(hitbox.Left, hitbox.Top)),
            (DragHandle.HitboxTopRight, new Point(hitbox.Right, hitbox.Top)),
            (DragHandle.HitboxBottomLeft, new Point(hitbox.Left, hitbox.Bottom)),
            (DragHandle.HitboxBottomRight, new Point(hitbox.Right, hitbox.Bottom)),
        ];
        var nearest = corners.MinBy(corner => Math.Max(Math.Abs(p.X - corner.Corner.X), Math.Abs(p.Y - corner.Corner.Y)));
        if (Math.Max(Math.Abs(p.X - nearest.Corner.X), Math.Abs(p.Y - nearest.Corner.Y)) <= GrabDistance)
        {
            return nearest.Handle;
        }

        return hitbox.Contains(p) ? DragHandle.HitboxMove : DragHandle.None;
    }

    private static PixelRect InSheet(SpriteFrame frame, PixelRect box) =>
        box with { X = frame.Region.X + box.X, Y = frame.Region.Y + box.Y };

    private static Rectangle ScreenRect(FrameView view, PixelRect sheet) =>
        new(view.ScreenX(sheet.X), view.ScreenY(sheet.Y), sheet.Width * view.Scale, sheet.Height * view.Scale);
}
