namespace Beacon.Core.Behaviors;

/// <summary>
/// Climbs straight up, flying, to <see cref="JawBat.RecoverHeight"/> above the ground below. No obstacle avoidance. Only
/// for an enemy that is an <see cref="ITargetSeeker"/>.
/// </summary>
public sealed class RecoverBehavior(FindGroundBelow findGroundBelow) : IBehaviorState
{
    public void OnStateEnter(IEnemy enemy)
    {
        var seeker = (ITargetSeeker)enemy;
        var position = new PixelPoint(seeker.Position.X, seeker.Position.Y);
        seeker.TargetPosition = position with { Y = findGroundBelow.Execute(position) - JawBat.RecoverHeight };
        enemy.KeepPlaying(EnemyAnimations.Flying);
        enemy.Velocity.X = 0;
    }

    public void OnStateUpdate(IEnemy enemy)
    {
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
