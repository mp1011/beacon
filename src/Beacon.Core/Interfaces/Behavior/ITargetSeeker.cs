namespace Beacon.Core.Interfaces.Behavior;

/// <summary>
/// Something that moves towards a target point. Its states choose <see cref="TargetPosition"/>; steering only reads it.
/// Both points are positions (origins) in world pixels. No pathfinding.
/// </summary>
public interface ITargetSeeker : IWalker
{
    /// <summary>Where it was placed, and returns to.</summary>
    PixelPoint HomePosition { get; set; }

    /// <summary>Where it wants to be now.</summary>
    PixelPoint TargetPosition { get; set; }

    /// <summary>How far to each side of home it drifts while idle, in pixels.</summary>
    int IdleDriftRange { get; }

    /// <summary>How far above the player's position it flies while chasing, in pixels.</summary>
    int ChaseHeight { get; }

    /// <summary>The furthest to the player's side it aims while chasing, in pixels.</summary>
    int ChaseReach { get; }

    /// <summary>Its sideways speed while chasing, in subpixels per fixed step.</summary>
    int ChaseSpeed { get; }
}

public static class TargetSeekerExtensions
{
    /// <summary>Puts it at home: both points are where it is now.</summary>
    public static void SettleHere(this ITargetSeeker seeker)
    {
        seeker.HomePosition = new PixelPoint(seeker.Position.X, seeker.Position.Y);
        seeker.TargetPosition = seeker.HomePosition;
    }

    /// <summary>Walks sideways towards the target; returns the direction (-1 left, 1 right, 0 when level with it).</summary>
    public static int WalkTowardsTarget(this ITargetSeeker seeker)
    {
        var direction = seeker.DirectionToTarget();
        seeker.Walk(direction);
        return direction;
    }

    /// <summary><see cref="WalkTowardsTarget"/>, at <see cref="ITargetSeeker.ChaseSpeed"/>.</summary>
    public static void RushTowardsTarget(this ITargetSeeker seeker) =>
        seeker.Velocity.X = seeker.DirectionToTarget() * seeker.ChaseSpeed;

    private static int DirectionToTarget(this ITargetSeeker seeker) =>
        Math.Sign(seeker.TargetPosition.X - seeker.Position.X);
}
