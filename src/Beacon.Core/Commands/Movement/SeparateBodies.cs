namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Stops two bodies' boxes overlapping after both have moved. Their boxes before the move say which axis they met on
/// and who was on which side. Sideways, each gives back the overlap in proportion to the other's width, so both move as
/// one and the wider body wins; velocities are kept. Vertically, the upper body stands on a grounded one, and two
/// airborne ones take their height-weighted velocity. A body is never pushed into a solid tile, nor down through a platform.
/// </summary>
public sealed class SeparateBodies(FindSolidTiles findSolidTiles, FindPlatformTops findPlatformTops)
{
    public void Execute(ICollidable first, PixelRect firstBefore, ICollidable second, PixelRect secondBefore)
    {
        if (!Overlap(a: first, b: second))
        {
            StandOnTop(upper: first, lower: second);
            StandOnTop(upper: second, lower: first);
            return;
        }

        var firstIsAbove = firstBefore.Y + firstBefore.Height <= secondBefore.Y;
        var secondIsAbove = secondBefore.Y + secondBefore.Height <= firstBefore.Y;
        if (firstIsAbove)
        {
            SeparateVertically(upper: first, lower: second);
        }
        else if (secondIsAbove)
        {
            SeparateVertically(upper: second, lower: first);
        }
        else if (2 * firstBefore.X + firstBefore.Width <= 2 * secondBefore.X + secondBefore.Width)
        {
            SeparateHorizontally(left: first, right: second);
        }
        else
        {
            SeparateHorizontally(left: second, right: first);
        }
    }

    private static bool Overlap(IBounded a, IBounded b) =>
        a.BoxLeft < b.BoxRight && b.BoxLeft < a.BoxRight && a.BoxTop < b.BoxBottom && b.BoxTop < a.BoxBottom;

    /// <summary>Like resting on a floor: gravity alone does not change the pixel every step.</summary>
    private static void StandOnTop(ICollidable upper, ICollidable lower)
    {
        if (lower.Collision.IsGrounded && upper.Velocity.Y >= 0 && upper.BoxBottom == lower.BoxTop
            && upper.BoxLeft < lower.BoxRight && lower.BoxLeft < upper.BoxRight)
        {
            Land(upper);
        }
    }

    private static void Land(ICollidable body)
    {
        body.Collision.IsGrounded = true;
        body.Subpixel.Y = 0;
        body.Velocity.Y = 0;
    }

    private void SeparateHorizontally(ICollidable left, ICollidable right)
    {
        // In subpixels, so that the shares add up and the boxes end flush.
        int Depth() => (left.BoxRight - right.BoxLeft) * IMovable.SubpixelsPerPixel + left.Subpixel.X - right.Subpixel.X;

        Push(body: left, x: -(Depth() * right.Width / (left.Width + right.Width)), y: 0);
        Push(body: right, x: Depth(), y: 0);

        // A tile may have stopped the right body short; the left one gives up the rest.
        if (Depth() > 0)
        {
            Push(body: left, x: -Depth(), y: 0);
        }
    }

    private void SeparateVertically(ICollidable upper, ICollidable lower)
    {
        int Depth() => (upper.BoxBottom - lower.BoxTop) * IMovable.SubpixelsPerPixel + upper.Subpixel.Y - lower.Subpixel.Y;

        if (lower.Collision.IsGrounded)
        {
            Push(body: upper, x: 0, y: -Depth());
            Land(upper);
            return;
        }

        var heights = upper.Height + lower.Height;
        var shared = (upper.Velocity.Y * upper.Height + lower.Velocity.Y * lower.Height) / heights;
        Push(body: upper, x: 0, y: -(Depth() * lower.Height / heights));
        Push(body: lower, x: 0, y: Depth());
        if (Depth() > 0)
        {
            Push(body: upper, x: 0, y: -Depth());
        }

        upper.Velocity.Y = shared;
        lower.Velocity.Y = shared;
    }

    /// <summary>Moves a body along one axis by less than a tile, stopping it flush against any solid tile, or on a platform.</summary>
    private void Push(ICollidable body, int x, int y)
    {
        var start = new PixelRect(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);
        var overlapped = findSolidTiles.Execute(left: start.X, top: start.Y, start.Width, start.Height);
        body.AddSubpixels(amountX: x, amountY: y);

        // A body already stuck in a tile is not clamped against it, which would throw it clear.
        var hits = findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height)
            .Where(t => !overlapped.Contains(t) && !overlapped.IsCeiling(tile: t, start))
            .ToList();
        if (y > 0)
        {
            hits.AddRange(findPlatformTops.Execute(
                body.BoxLeft,
                body.Width,
                fromY: start.Y + start.Height,
                toY: body.BoxBottom
            ));
        }

        if (hits.Count == 0)
        {
            return;
        }

        if (x != 0)
        {
            body.BoxLeft = x > 0
                ? hits.Min(t => t.X) * TileMap.TileSize - body.Width
                : (hits.Max(t => t.X) + 1) * TileMap.TileSize;
            body.Subpixel.X = 0;
        }
        else
        {
            body.BoxTop = y > 0
                ? hits.Min(t => t.Y) * TileMap.TileSize - body.Height
                : (hits.Max(t => t.Y) + 1) * TileMap.TileSize;
            body.Subpixel.Y = 0;
        }
    }
}
