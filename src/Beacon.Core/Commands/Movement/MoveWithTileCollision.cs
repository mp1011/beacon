namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body by its velocity for one fixed step, X then Y, stopping its box flush against solid tiles.
/// Collision uses whole pixels only. Assumes each axis moves less than one tile per step.
/// <para>
/// A box that already overlaps solid tiles (see <see cref="PushOutOfTiles"/>) is not thrown clear by them: it may move
/// out of them and fall from them, and slide along a ceiling it pokes into, but not move further into them. Every other
/// tile blocks as usual.
/// </para>
/// <para>A platform blocks only a box moving down or resting, whose bottom is at or above the platform's top.</para>
/// </summary>
public sealed class MoveWithTileCollision(FindSolidTiles findSolidTiles, FindPlatformTops findPlatformTops)
{
    public void Execute(ICollidable body)
    {
        var start = new PixelRect(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);
        var overlapped = findSolidTiles.Execute(left: start.X, top: start.Y, start.Width, start.Height);
        MoveHorizontally(body, start, overlapped);
        MoveVertically(body, start, overlapped);
    }

    private void MoveHorizontally(ICollidable body, PixelRect start, IReadOnlyList<TileCoordinate> overlapped)
    {
        var direction = Math.Sign(body.Velocity.X);

        // Passable: a ceiling, or an overlapped tile that this move leaves behind.
        bool Blocks(TileCoordinate tile) =>
            !overlapped.IsCeiling(tile, start)
            && (!overlapped.Contains(tile)
                || direction * ((2 * tile.X + 1) * TileMap.TileSize - (2 * start.X + start.Width)) > 0);

        body.Collision.HitWall = false;
        var (x, subpixel) = (body.Position.X, body.Subpixel.X);
        body.AddSubpixels(amountX: body.Velocity.X, amountY: 0);
        var hits = findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height).Where(Blocks).ToList();
        if (hits.Count > 0 && body.Velocity.X != 0)
        {
            if (hits.Any(overlapped.Contains))
            {
                body.Position.X = x;
                body.Subpixel.X = subpixel;
            }
            else
            {
                body.BoxLeft = body.Velocity.X > 0
                    ? hits.Min(t => t.X) * TileMap.TileSize - body.Width
                    : (hits.Max(t => t.X) + 1) * TileMap.TileSize;
            }

            StopAtWall(body);
        }
        else if (body.Velocity.X != 0 && IsAgainstWall(body, Blocks))
        {
            // A speed too low to change pixel would otherwise build up into a wall the body is already touching.
            StopAtWall(body);
        }
    }

    private static void StopAtWall(ICollidable body)
    {
        body.Subpixel.X = 0;
        body.Velocity.X = 0;
        body.Collision.HitWall = true;
    }

    private bool IsAgainstWall(ICollidable body, Func<TileCoordinate, bool> blocks)
    {
        var column = body.Velocity.X > 0 ? body.BoxRight : body.BoxLeft - 1;
        return findSolidTiles.Execute(left: column, body.BoxTop, width: 1, body.Height).Any(blocks);
    }

    private void MoveVertically(ICollidable body, PixelRect start, IReadOnlyList<TileCoordinate> overlapped)
    {
        // Rising further into an overlapped tile is stopped; falling leaves them, and the ceiling, behind.
        var rising = body.Velocity.Y < 0;

        bool Blocks(TileCoordinate tile) => rising
            ? !overlapped.Contains(tile) || (2 * tile.Y + 1) * TileMap.TileSize < 2 * start.Y + start.Height
            : !overlapped.Contains(tile) && !overlapped.IsCeiling(tile, start);

        body.Collision.IsGrounded = false;
        body.Collision.HitCeiling = false;
        body.Collision.OnPlatform = false;
        var (y, subpixel) = (body.Position.Y, body.Subpixel.Y);
        body.AddSubpixels(amountX: 0, amountY: body.Velocity.Y);
        var hits = findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height).Where(Blocks).ToList();
        if (!rising)
        {
            // Sideways movement does not change the box's bottom, so the start of the step's still holds.
            hits.AddRange(PlatformsCrossed(body, fromY: start.Y + start.Height));
        }

        if (hits.Count > 0 && body.Velocity.Y != 0)
        {
            body.Collision.IsGrounded = body.Velocity.Y > 0;
            body.Collision.HitCeiling = rising;
            // Clamping against a tile the box was already in, or under, would throw it downward.
            if (hits.Any(t => overlapped.Contains(t) || overlapped.IsCeiling(tile: t, start)))
            {
                body.Position.Y = y;
                body.Subpixel.Y = subpixel;
            }
            else
            {
                body.BoxTop = rising
                    ? (hits.Max(t => t.Y) + 1) * TileMap.TileSize
                    : hits.Min(t => t.Y) * TileMap.TileSize - body.Height;
            }

            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }
        else if (body.Velocity.Y >= 0 && (HasSolidBelow(body, Blocks) || HasPlatformBelow(body)))
        {
            // Gravity alone does not change the pixel every step, so resting on a floor is detected directly.
            body.Collision.IsGrounded = true;
            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }

        body.Collision.OnPlatform =
            body.Collision.IsGrounded && HasPlatformBelow(body) && !HasSolidBelow(body, Blocks);
    }

    private bool HasSolidBelow(ICollidable body, Func<TileCoordinate, bool> blocks) =>
        findSolidTiles.Execute(body.BoxLeft, top: body.BoxBottom, body.Width, height: 1).Any(blocks);

    private bool HasPlatformBelow(ICollidable body) =>
        findPlatformTops.Execute(body.BoxLeft, body.Width, fromY: body.BoxBottom, toY: body.BoxBottom + 1).Count > 0;

    /// <summary>The platforms a box bottom has come down through since it was at <paramref name="fromY"/>.</summary>
    private IReadOnlyList<TileCoordinate> PlatformsCrossed(ICollidable body, int fromY) =>
        findPlatformTops.Execute(body.BoxLeft, body.Width, fromY, toY: body.BoxBottom);
}
