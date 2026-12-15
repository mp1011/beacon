namespace Beacon.Core.Models.Behavior;

/// <summary>
/// A node in an enemy's state machine: the behavior it runs, the action whose stamina cost entering spends and where it
/// can go next. Holds nothing about any one enemy, and does not change once the machine is built.
/// </summary>
public sealed class EnemyBehaviorState<TEnemy>(IBehaviorState<TEnemy> behavior, string? staminaAction = null)
    where TEnemy : IEnemy
{
    public IBehaviorState<TEnemy> Behavior { get; } = behavior;

    /// <summary>
    /// One of <see cref="EnemyActions"/>, or null for free. The cost itself is the enemy's
    /// (<see cref="IEnemy.StaminaCosts"/>), so it is tuned in data.
    /// </summary>
    public string? StaminaAction { get; } = staminaAction;

    /// <summary>Added while the machine is built, since states can lead back to each other.</summary>
    public List<BehaviorTransition<TEnemy>> Transitions { get; } = [];
}
