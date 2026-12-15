namespace Beacon.Core.Behaviors;

/// <summary>Stands still, facing the player while they are in sight.</summary>
public sealed class IdleBehavior(SensePlayer sensePlayer) : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Idle);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        var (offset, inSight) = sensePlayer.Execute(enemy);
        if (inSight && offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        enemy.Walk(0);
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
