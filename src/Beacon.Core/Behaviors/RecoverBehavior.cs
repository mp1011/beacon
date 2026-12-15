namespace Beacon.Core.Behaviors;

/// <summary>
/// Climbs straight up, flying, to <see cref="JawBat.RecoverHeight"/> above the ground below. No obstacle avoidance. Only
/// for an enemy that is an <see cref="ITargetSeeker"/>.
/// </summary>
public sealed class RecoverBehavior(FindGroundBelow findGroundBelow) : IBehaviorState<JawBat>
{
    public void OnStateEnter(JawBat enemy)
    {
        var position = new PixelPoint(enemy.Position.X, enemy.Position.Y);
        enemy.TargetPosition = position with { Y = findGroundBelow.Execute(position) - enemy.RecoverHeight };
        enemy.KeepPlaying(EnemyAnimations.Flying);
        enemy.Velocity.X = 0;
    }

    public void OnStateUpdate(JawBat enemy)
    {
    }
}
