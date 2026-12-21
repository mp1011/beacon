namespace Beacon.Core.Behaviors;

/// <summary>
/// Another behavior, run while the attack cooldown counts down (see <see cref="IEnemy.AttackCooldownStepsLeft"/>). The
/// machine decides what the enemy may do once it has run out.
/// </summary>
public sealed class CooldownBehavior<TEnemy>(IBehaviorState<TEnemy> inner) : IBehaviorState<TEnemy>
    where TEnemy : IEnemy
{
    public void OnStateEnter(TEnemy enemy) => inner.OnStateEnter(enemy);

    public void OnStateUpdate(TEnemy enemy)
    {
        if (enemy.AttackCooldownStepsLeft > 0)
        {
            enemy.AttackCooldownStepsLeft--;
        }

        inner.OnStateUpdate(enemy);
    }

    public void OnStateExit(TEnemy enemy) => inner.OnStateExit(enemy);
}
