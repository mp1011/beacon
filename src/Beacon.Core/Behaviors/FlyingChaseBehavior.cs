namespace Beacon.Core.Behaviors;

/// <summary>
/// Flies after the player, aiming above and beside them (<see cref="TargetBesidePlayer"/>) and facing them. No
/// pathfinding. Only for an enemy that is an <see cref="ITargetSeeker"/>.
/// </summary>
public sealed class FlyingChaseBehavior(SensePlayer sensePlayer, TargetBesidePlayer targetBesidePlayer) : IBehaviorState
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Flying);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        var seeker = (ITargetSeeker)enemy;
        targetBesidePlayer.Execute(seeker);
        seeker.RushTowardsTarget();

        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
