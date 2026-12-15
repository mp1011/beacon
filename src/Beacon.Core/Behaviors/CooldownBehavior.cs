namespace Beacon.Core.Behaviors;

/// <summary>
/// Another behavior, run while the attack cooldown counts down (see <see cref="IEnemy.AttackCooldownStepsLeft"/>). The
/// machine decides what the enemy may do once it has run out.
/// </summary>
public sealed class CooldownBehavior(IBehaviorState<IEnemy> inner) : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy) => inner.OnStateEnter(enemy);

    public void OnStateUpdate(IEnemy enemy)
    {
        if (enemy.AttackCooldownStepsLeft > 0)
        {
            enemy.AttackCooldownStepsLeft--;
        }

        inner.OnStateUpdate(enemy);
    }

    public void OnStateExit(IEnemy enemy) => inner.OnStateExit(enemy);
}
