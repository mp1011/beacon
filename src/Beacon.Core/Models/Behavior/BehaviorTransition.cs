namespace Beacon.Core.Models.Behavior;

/// <summary>
/// A way from one state to another, open while <see cref="Condition"/> is true. When several are open the highest
/// <see cref="Priority"/> wins; between equals there is no guarantee.
/// </summary>
public sealed record BehaviorTransition(EnemyBehaviorState Next, Func<IEnemy, bool> Condition, int Priority);
