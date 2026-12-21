namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Whether a body would be over empty space if it moved <c>distance</c> pixels in a direction (-1 left, 1 right): there
/// is neither a solid tile nor a platform just below the box's leading edge that far on. Nothing to do with how it
/// would get there, so any walker can use it to stop short of a ledge.
/// </summary>
public sealed class IsLedgeAhead(FindSolidTiles findSolidTiles, FindPlatformTops findPlatformTops)
{
    public bool Execute(ICollidable body, int direction, int distance)
    {
        var x = direction > 0 ? body.BoxRight - 1 + distance : body.BoxLeft - distance;
        var below = body.BoxBottom;
        return findSolidTiles.Execute(left: x, top: below, width: 1, height: 1).Count == 0
            && findPlatformTops.Execute(left: x, width: 1, fromY: below, toY: below + 1).Count == 0;
    }
}
