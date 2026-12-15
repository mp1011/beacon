namespace Beacon.Core.Interfaces.Behavior;

/// <summary>
/// A behavior, detached from any particular state machine or enemy. Implementations are stateless: whatever they need to
/// remember is on the enemy.
/// </summary>
public interface IBehaviorState
{
    /// <summary>Once, on the step the enemy enters this state.</summary>
    void OnStateEnter(IEnemy enemy);

    /// <summary>Once per step while the enemy is in this state, from the step after it entered.</summary>
    void OnStateUpdate(IEnemy enemy)
    {
    }

    /// <summary>Once, on the step the enemy leaves this state.</summary>
    void OnStateExit(IEnemy enemy)
    {
    }
}
