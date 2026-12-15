namespace Beacon.Core.Models.Behavior;

/// <summary>
/// A way from one state to another, open while <see cref="Condition"/> is true. When several are open the highest
/// <see cref="Priority"/> wins; between equals there is no guarantee.
/// </summary>
public sealed record BehaviorTransition<TEnemy>(EnemyBehaviorState<TEnemy> Next, Func<TEnemy, bool> Condition, int Priority)
    where TEnemy : IEnemy;
