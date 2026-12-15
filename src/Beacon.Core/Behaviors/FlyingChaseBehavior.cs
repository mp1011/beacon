namespace Beacon.Core.Behaviors;

/// <summary>
/// Flies after the player, aiming above and beside them (<see cref="TargetBesidePlayer"/>) and facing them. No
/// pathfinding. Only for an enemy that is an <see cref="ITargetSeeker"/>.
/// </summary>
public sealed class FlyingChaseBehavior(SensePlayer sensePlayer, TargetBesidePlayer targetBesidePlayer) : IBehaviorState<ITargetSeeker>
{
    public void OnStateEnter(ITargetSeeker enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Flying);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(ITargetSeeker enemy)
    {
        targetBesidePlayer.Execute(enemy);
        enemy.RushTowardsTarget();

        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }
    }
}
