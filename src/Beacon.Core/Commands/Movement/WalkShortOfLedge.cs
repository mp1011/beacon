namespace Beacon.Core.Commands.Movement;

/// <summary>
/// One fixed step of walking in a direction (-1 left, 1 right, 0 to stand) with <see cref="AccelerateWalk"/>, unless
/// the walker could not stop before a ledge in the way it would then be going (see <see cref="IsLedgeAhead"/>): then
/// it only slows down. Returns the direction it was stopped from, or 0 when nothing stopped it.
/// </summary>
public sealed class WalkShortOfLedge(
    AccelerateWalk accelerateWalk,
    CalculateStoppingDistance calculateStoppingDistance,
    IsLedgeAhead isLedgeAhead)
{
    /// <summary>Pixels kept clear of a ledge beyond the stopping distance, which is rounded to subpixels.</summary>
    private const int LedgeMargin = 2;

    public int Execute(IEnemy walker, int direction, int acceleration)
    {
        var before = walker.Velocity.X;
        accelerateWalk.Execute(walker: walker, direction: direction, acceleration: acceleration);
        var after = walker.Velocity.X;
        if (after == 0)
        {
            return 0;
        }

        var distance = calculateStoppingDistance.Execute(speed: after, deceleration: acceleration) + LedgeMargin;
        if (!isLedgeAhead.Execute(body: walker, direction: Math.Sign(after), distance))
        {
            return 0;
        }

        walker.Velocity.X = before;
        accelerateWalk.Execute(walker: walker, direction: 0, acceleration: acceleration);
        return Math.Sign(after);
    }
}
