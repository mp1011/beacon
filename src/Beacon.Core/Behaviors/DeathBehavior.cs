namespace Beacon.Core.Behaviors;

/// <summary>Plays Dead once and stays on its last frame, standing still. No machine leaves it.</summary>
public sealed class DeathBehavior : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.Play(EnemyAnimations.Dead, loops: false);
        enemy.PendingKnockbackDirection = 0;
        enemy.KnockbackStepsLeft = 0;
        enemy.Walk(0);
    }

    public void OnStateUpdate(IEnemy enemy) => enemy.Walk(0);

    public void OnStateExit(IEnemy enemy)
    {
    }
}
