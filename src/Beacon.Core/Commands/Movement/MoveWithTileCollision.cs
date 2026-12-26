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
/// <para>
/// On a slant the bottom of the box follows the line at the body's origin (<see cref="MoveAlongSlants"/>), and under a
/// slanted ceiling its top stays below it there.
/// </para>
/// </summary>
[ExceedsDependencyLimit("Boxes and slants are looked up apart, and both decide each axis.")]
public sealed class MoveWithTileCollision(
    FindBlockingTiles findBlockingTiles,
    FindPlatformTops findPlatformTops,
    FindJoinedTiles findJoinedTiles,
    FindFloorSurface findFloorSurface,
    IsNearSlant isNearSlant,
    MoveAlongSlants moveAlongSlants)
{
    public void Execute(ICollidable body)
    {
        MoveHorizontally(body);
        LeaveSlant(body);
        MoveVertically(body);
    }

    private void MoveHorizontally(ICollidable body)
    {
        body.Collision.HitWall = false;
        if (body.Velocity.X == 0)
        {
            return;
        }

        var start = body.WorldBox;
        var reach = Math.Abs(body.Velocity.X) / IMovable.SubpixelsPerPixel + 1;
        if (isNearSlant.Execute(start with { X = start.X - reach, Width = start.Width + 2 * reach }))
        {
            var grounded = body.Collision.IsGrounded && body.Velocity.Y >= 0;
            if (moveAlongSlants.Execute(body, amount: body.Velocity.X, grounded))
            {
                StopAtWall(body);
            }

            return;
        }

        var overlapped = Overlapped(body, start);
        var direction = Math.Sign(body.Velocity.X);
        bool Blocks(BlockingTile found) => overlapped.BlocksSideways(found.Tile, start, direction);

        var (x, subpixel) = (body.Position.X, body.Subpixel.X);
        body.AddSubpixels(amountX: body.Velocity.X, amountY: 0);
        var hits = Find(body, from: start, area: body.WorldBox).Where(Blocks).Select(found => found.Tile).ToList();
        if (hits.Count > 0)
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
        else if (Find(body, from: start, area: Beside(body)).Any(Blocks))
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

    /// <summary>The column of pixels next to the box on the side it is moving to.</summary>
    private static PixelRect Beside(ICollidable body) =>
        body.WorldBox with { X = body.Velocity.X > 0 ? body.BoxRight : body.BoxLeft - 1, Width = 1 };

    /// <summary>
    /// A body put inside a slanted floor, by spawning on its tile or being pushed, goes up to its line. Nothing gets in
    /// by moving: its full-height sides and its underside are solid, and its line has no breaks.
    /// </summary>
    private void LeaveSlant(ICollidable body)
    {
        if (findFloorSurface.Execute(x: body.Position.X, bottom: body.BoxBottom, rows: 0) is { } floor
            && floor.Shape.Type == TileType.SlantFloor
            && floor.Y < body.BoxBottom)
        {
            body.BoxTop = floor.Y - body.Height;
        }
    }

    private void MoveVertically(ICollidable body)
    {
        // Rising further into an overlapped tile is stopped; falling leaves them, and the ceiling, behind.
        var start = body.WorldBox;
        var overlapped = Overlapped(body, start);
        var rising = body.Velocity.Y < 0;

        bool Blocks(BlockingTile found) => rising
            ? !overlapped.Contains(found.Tile) || (2 * found.Tile.Y + 1) * TileMap.TileSize < 2 * start.Y + start.Height
            : !overlapped.Contains(found.Tile) && !overlapped.IsCeiling(found.Tile, start);

        body.Collision.IsGrounded = false;
        body.Collision.HitCeiling = false;
        body.Collision.OnPlatform = false;
        var (y, subpixel) = (body.Position.Y, body.Subpixel.Y);
        body.AddSubpixels(amountX: 0, amountY: body.Velocity.Y);
        var hits = Find(body, from: start, area: body.WorldBox).Where(Blocks).ToList();
        if (!rising)
        {
            hits.AddRange(PlatformsIn(body, from: start, toY: body.BoxBottom));
        }

        if (hits.Count > 0 && body.Velocity.Y != 0)
        {
            body.Collision.IsGrounded = body.Velocity.Y > 0;
            body.Collision.HitCeiling = rising;
            // Clamping against a tile the box was already in, or under, would throw it downward.
            if (hits.Any(hit => overlapped.Contains(hit.Tile) || overlapped.IsCeiling(hit.Tile, start)))
            {
                body.Position.Y = y;
                body.Subpixel.Y = subpixel;
            }
            else
            {
                body.BoxTop = rising ? hits.Max(hit => hit.Bottom) : hits.Min(hit => hit.Top) - body.Height;
            }

            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }

        var below = body.Velocity.Y >= 0 && !body.Collision.HitCeiling ? FindBelow(body, start).Where(Blocks).ToList() : [];
        if (below.Count > 0 && !body.Collision.IsGrounded)
        {
            // Gravity alone does not change the pixel every step, so resting on a floor is detected directly.
            body.Collision.IsGrounded = true;
            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }

        body.Collision.OnPlatform = body.Collision.IsGrounded && below.Count > 0 && below.TrueForAll(found => found.IsPlatform);
    }

    private IReadOnlyList<BlockingTile> Find(ICollidable body, PixelRect from, PixelRect area) =>
        findBlockingTiles.Execute(originX: body.Position.X, from, area);

    private List<TileCoordinate> Overlapped(ICollidable body, PixelRect start) =>
        [.. Find(body, from: start, area: start).Select(found => found.Tile)];

    /// <summary>What the body is standing on: whatever stops it in the row of pixels under its box.</summary>
    private IEnumerable<BlockingTile> FindBelow(ICollidable body, PixelRect start) =>
        Find(body, from: body.WorldBox, area: body.WorldBox with { Y = body.BoxBottom, Height = 1 })
            .Concat(PlatformsIn(body, from: start with { Y = body.BoxTop }, toY: body.BoxBottom + 1));

    /// <summary>The flat platforms a box bottom would come down on between a box and a pixel row, but for joined ground.</summary>
    private IEnumerable<BlockingTile> PlatformsIn(ICollidable body, PixelRect from, int toY)
    {
        var tops = findPlatformTops.Execute(body.BoxLeft, body.Width, fromY: from.Y + from.Height, toY);
        if (tops.Count == 0)
        {
            return [];
        }

        var joined = findJoinedTiles.Execute(originX: body.Position.X, box: from, ceiling: false);
        return tops
            .Where(tile => !(joined.TryGetValue(key: tile.X, value: out var floor) && tile.Y >= floor))
            .Select(tile => new BlockingTile(
                tile,
                Top: tile.Y * TileMap.TileSize,
                Bottom: (tile.Y + 1) * TileMap.TileSize,
                IsPlatform: true
            ));
    }
}
