namespace Beacon.Core.Behaviors;

/// <summary>
/// Flies after the player, aiming above and beside them (<see cref="TargetBesidePlayer"/>) and facing them. No
/// pathfinding. It flaps (<see cref="FlapWings"/>) on every step, so only for an <see cref="IFlyer"/>.
/// </summary>
public sealed class FlyingChaseBehavior(SensePlayer sensePlayer, TargetBesidePlayer targetBesidePlayer, FlapWings flapWings)
    : IBehaviorState<IFlyer>
{
    public void OnStateEnter(IFlyer enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Flying);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(IFlyer enemy)
    {
        targetBesidePlayer.Execute(enemy);
        enemy.RushTowardsTarget();

        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        flapWings.Execute(enemy);
    }
}
