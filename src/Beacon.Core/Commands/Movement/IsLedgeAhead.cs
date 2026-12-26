namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Whether a body would be over empty space if it moved <c>distance</c> pixels in a direction (-1 left, 1 right): there
/// is neither a solid tile nor a platform just below the box's leading edge that far on. Nothing to do with how it
/// would get there, so any walker can use it to stop short of a ledge. Ground that slants away is not a ledge.
/// </summary>
public sealed class IsLedgeAhead(
    FindBlockingTiles findBlockingTiles,
    FindPlatformTops findPlatformTops,
    FindFloorSurface findFloorSurface,
    IsNearSlant isNearSlant)
{
    public bool Execute(ICollidable body, int direction, int distance)
    {
        var x = direction > 0 ? body.BoxRight - 1 + distance : body.BoxLeft - distance;
        var below = body.BoxBottom;
        var way = body.WorldBox with { X = Math.Min(body.BoxLeft, x), Width = body.Width + distance };
        if (isNearSlant.Execute(way)
            && findFloorSurface.Execute(x: body.Position.X, bottom: below) is { } floor
            && floor.Y == below)
        {
            return IsLedgeAlongFloor(body, to: x, direction, below);
        }

        return !IsBlocked(body, x, y: below)
            && findPlatformTops.Execute(left: x, width: 1, fromY: below, toY: below + 1).Count == 0;
    }

    /// <summary>Follows the floor a pixel at a time, up and down slants, until it drops away. A wall is not a ledge.</summary>
    private bool IsLedgeAlongFloor(ICollidable body, int to, int direction, int below)
    {
        for (var x = body.Position.X + direction; (to - x) * direction >= 0; x += direction)
        {
            if (findFloorSurface.Execute(x, bottom: below) is not { } floor || Math.Abs(floor.Y - below) > 1)
            {
                return !IsBlocked(body, x, y: below - 1);
            }

            below = floor.Y;
        }

        return false;
    }

    private bool IsBlocked(ICollidable body, int x, int y) => findBlockingTiles.Execute(
        originX: body.Position.X,
        from: body.WorldBox,
        area: new PixelRect(X: x, Y: y, Width: 1, Height: 1)
    ).Count > 0;
}
