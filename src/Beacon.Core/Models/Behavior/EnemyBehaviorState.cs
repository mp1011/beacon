namespace Beacon.Core.Models.Behavior;

/// <summary>
/// A node in an enemy's state machine: the behavior it runs, what it costs to enter and where it can go next. Holds
/// nothing about any one enemy, and does not change once the machine is built.
/// </summary>
public sealed class EnemyBehaviorState(IBehaviorState behavior, int staminaCost = 0)
{
    public IBehaviorState Behavior { get; } = behavior;

    /// <summary>The enemy needs at least this much stamina to enter.</summary>
    public int StaminaCost { get; } = staminaCost;

    /// <summary>Added while the machine is built, since states can lead back to each other.</summary>
    public List<BehaviorTransition> Transitions { get; } = [];
}
