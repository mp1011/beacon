namespace Beacon.Core.Interfaces.Behavior;

/// <summary>
/// A behavior, detached from any particular state machine or enemy. Implementations are stateless: whatever they need to
/// remember is on the enemy. <typeparamref name="TEnemy"/> is the least an enemy must be to run it: a behavior that works
/// on any enemy is an <c>IBehaviorState&lt;IEnemy&gt;</c>, and (it being contravariant) fits any enemy's machine, while one
/// that needs an enemy's own tuning names that enemy, so it is checked at compile time rather than cast.
/// </summary>
public interface IBehaviorState<in TEnemy>
    where TEnemy : IEnemy
{
    /// <summary>Once, on the step the enemy enters this state.</summary>
    void OnStateEnter(TEnemy enemy);

    /// <summary>Once per step while the enemy is in this state, from the step after it entered.</summary>
    void OnStateUpdate(TEnemy enemy)
    {
    }

    /// <summary>Once, on the step the enemy leaves this state.</summary>
    void OnStateExit(TEnemy enemy)
    {
    }
}
