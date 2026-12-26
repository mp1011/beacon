namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body sideways by a number of subpixels where there are slants, a pixel at a time so that it follows them
/// (<see cref="StepAlongFloor"/>), and stops it before anything that blocks it. Returns whether it was stopped, which
/// includes resting against something it would enter with the next pixel. Tiles in <c>overlapped</c>, which the box was
/// already in, only stop it from going further in (see <see cref="MoveWithTileCollision"/>).
/// </summary>
public sealed class MoveAlongSlants(StepAlongFloor stepAlongFloor, FindBlockingTiles findBlockingTiles)
{
    public bool Execute(ICollidable body, int amount, bool grounded)
    {
        var start = body.WorldBox;
        var overlapped = findBlockingTiles.Execute(originX: body.Position.X, from: start, area: start)
            .Select(found => found.Tile)
            .ToList();
        var from = body.Position.X;
        body.AddSubpixels(amountX: amount, amountY: 0);
        var target = body.Position.X;
        body.Position.X = from;
        var direction = Math.Sign(amount);
        while (body.Position.X != target)
        {
            if (!TryStep(body, direction, grounded, start, overlapped))
            {
                body.Subpixel.X = 0;
                return true;
            }
        }

        // Would the next pixel be blocked? Then it is resting against it.
        var (x, y) = (body.Position.X, body.Position.Y);
        var free = direction == 0 || TryStep(body, direction, grounded, start, overlapped);
        (body.Position.X, body.Position.Y) = (x, y);
        return !free;
    }

    /// <summary>Takes one step, or leaves the body where it is and returns false if that is blocked.</summary>
    private bool TryStep(
        ICollidable body,
        int direction,
        bool grounded,
        PixelRect start,
        IReadOnlyList<TileCoordinate> overlapped)
    {
        var (x, y) = (body.Position.X, body.Position.Y);
        stepAlongFloor.Execute(body, direction, grounded);
        var box = body.WorldBox;
        if (!findBlockingTiles.Execute(originX: body.Position.X, from: box, area: box)
            .Any(found => overlapped.BlocksSideways(found.Tile, start, direction)))
        {
            return true;
        }

        (body.Position.X, body.Position.Y) = (x, y);
        return false;
    }
}
