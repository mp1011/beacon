namespace Beacon.Core.Behaviors;

/// <summary>
/// Flies, drifting back and forth across <see cref="ITargetSeeker.HomePosition"/> at home height, facing the way it goes.
/// It turns back at the end of its range, or when a tile stops it. Only for an enemy that is an <see cref="ITargetSeeker"/>.
/// </summary>
public sealed class HoverBehavior : IBehaviorState
{
    public void OnStateEnter(IEnemy enemy)
    {
        var seeker = (ITargetSeeker)enemy;
        enemy.KeepPlaying(EnemyAnimations.Flying);
        DriftTo(enemy, side: 1);
        Face(enemy, direction: seeker.WalkTowardsTarget());
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        var seeker = (ITargetSeeker)enemy;
        var side = Math.Sign(seeker.TargetPosition.X - seeker.HomePosition.X);
        var arrived = side * (seeker.TargetPosition.X - seeker.Position.X) <= 0;

        // It was walking last step, so no speed now means a tile stopped it.
        if (arrived || seeker.Velocity.X == 0)
        {
            DriftTo(enemy, side: -side);
        }

        Face(enemy, direction: seeker.WalkTowardsTarget());
    }

    public void OnStateExit(IEnemy enemy)
    {
    }

    /// <summary>Targets the end of the drift range on one side of home.</summary>
    private static void DriftTo(IEnemy enemy, int side)
    {
        var seeker = (ITargetSeeker)enemy;
        var home = seeker.HomePosition;
        seeker.TargetPosition = home with { X = home.X + side * seeker.IdleDriftRange };
    }

    private static void Face(IEnemy enemy, int direction)
    {
        if (direction != 0)
        {
            enemy.FacingLeft = direction < 0;
        }
    }
}
