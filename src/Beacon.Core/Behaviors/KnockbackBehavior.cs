namespace Beacon.Core.Behaviors;

/// <summary>
/// Reacts to a hit (see <see cref="IEnemy.PendingKnockbackDirection"/>): plays Hurt once and is knocked back for a few
/// steps, then stands.
/// </summary>
public sealed class KnockbackBehavior(KnockbackSettings settings) : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.Play(EnemyAnimations.Hurt, loops: false);
        enemy.Velocity.X = enemy.PendingKnockbackDirection * settings.Speed;
        enemy.KnockbackStepsLeft = settings.Steps;
        enemy.PendingKnockbackDirection = 0;
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        if (enemy.KnockbackStepsLeft > 0 && --enemy.KnockbackStepsLeft == 0)
        {
            enemy.Velocity.X = 0;
        }
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
