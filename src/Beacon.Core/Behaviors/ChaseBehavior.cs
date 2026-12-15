namespace Beacon.Core.Behaviors;

/// <summary>Walks toward the player, facing them. No pathfinding.</summary>
public sealed class ChaseBehavior(SensePlayer sensePlayer) : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Walk);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        enemy.Walk(Math.Sign(offset));
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
