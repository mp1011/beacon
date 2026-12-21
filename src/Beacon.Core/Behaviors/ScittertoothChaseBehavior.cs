namespace Beacon.Core.Behaviors;

/// <summary>
/// Walks a Scittertooth toward the player, facing them, with the same gradual speed changes as pacing, so it overshoots
/// a little when the player jumps over it. It brakes in time to stop short of a ledge between it and the player and waits there, facing
/// them, until they are on the other side. No pathfinding.
/// </summary>
public sealed class ScittertoothChaseBehavior(SensePlayer sensePlayer, WalkShortOfLedge walkShortOfLedge)
    : IBehaviorState<Scittertooth>
{
    public void OnStateEnter(Scittertooth enemy)
    {
        enemy.PaceDirection = 0;
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(Scittertooth enemy)
    {
        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        if (enemy.Collision.IsGrounded)
        {
            walkShortOfLedge.Execute(walker: enemy, direction: Math.Sign(offset), acceleration: enemy.Acceleration);
        }

        enemy.KeepPlaying(enemy.Velocity.X != 0 ? EnemyAnimations.Walk : EnemyAnimations.Idle);
    }

    public void OnStateExit(Scittertooth enemy)
    {
    }
}
