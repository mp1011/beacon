namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// The orc's state machine; returns its initial state. Idle until the player is in sight, chase them to the attack
/// distance (a wall just stops it), then swing. A swing is not interrupted by the player leaving. After one it goes on
/// idling or chasing in cooling states, which cannot swing until the cooldown runs out. A hit interrupts anything,
/// including an earlier hit, and outlasts any cooldown, so none carries past it.
/// </summary>
[ExceedsDependencyLimit("One per state of the orc's machine, plus the sensing its conditions need.")]
public sealed class BuildOrcBehavior(
    IdleBehavior idleBehavior,
    ChaseBehavior chaseBehavior,
    MeleeAttackBehavior meleeAttackBehavior,
    KnockbackBehavior knockbackBehavior,
    SensePlayer sensePlayer)
{
    private const int RestPriority = 0;
    private const int ChasePriority = 1;
    private const int AttackPriority = 2;
    private const int HurtPriority = 3;

    public EnemyBehaviorState Execute()
    {
        var idle = new EnemyBehaviorState(idleBehavior);
        var chase = new EnemyBehaviorState(chaseBehavior);
        var attack = new EnemyBehaviorState(meleeAttackBehavior);
        var hurt = new EnemyBehaviorState(knockbackBehavior);
        var coolingIdle = new EnemyBehaviorState(new CooldownBehavior(idleBehavior));
        var coolingChase = new EnemyBehaviorState(new CooldownBehavior(chaseBehavior));

        Add(idle, attack, CanAttack, AttackPriority);
        Add(idle, chase, ShouldChase, ChasePriority);

        Add(chase, attack, CanAttack, AttackPriority);
        Add(chase, idle, enemy => !ShouldChase(enemy), RestPriority);

        Add(attack, coolingChase, enemy => SwingIsOver(enemy) && ShouldChase(enemy), ChasePriority);
        Add(attack, coolingIdle, SwingIsOver, RestPriority);

        Add(coolingIdle, coolingChase, enemy => !HasCooledDown(enemy) && ShouldChase(enemy), ChasePriority);
        Add(coolingChase, coolingIdle, enemy => !HasCooledDown(enemy) && !ShouldChase(enemy), RestPriority);

        foreach (var cooling in new[] { coolingIdle, coolingChase })
        {
            Add(cooling, attack, enemy => HasCooledDown(enemy) && CanAttack(enemy), AttackPriority);
            Add(cooling, chase, enemy => HasCooledDown(enemy) && ShouldChase(enemy), ChasePriority);
            Add(cooling, idle, HasCooledDown, RestPriority);
        }

        Add(hurt, chase, enemy => HasRecovered(enemy) && ShouldChase(enemy), ChasePriority);
        Add(hurt, idle, HasRecovered, RestPriority);

        foreach (var state in new[] { idle, chase, attack, hurt, coolingIdle, coolingChase })
        {
            Add(state, hurt, enemy => enemy.PendingKnockbackDirection != 0, HurtPriority);
        }

        return idle;
    }

    private static void Add(EnemyBehaviorState from, EnemyBehaviorState to, Func<IEnemy, bool> condition, int priority) =>
        from.Transitions.Add(new BehaviorTransition(to, condition, priority));

    private static bool SwingIsOver(IEnemy enemy) => enemy.IsOver(EnemyAnimations.Attack);

    private static bool HasCooledDown(IEnemy enemy) => enemy.AttackCooldownStepsLeft == 0;

    private static bool HasRecovered(IEnemy enemy) => enemy.KnockbackStepsLeft == 0 && enemy.IsOver(EnemyAnimations.Hurt);

    private bool ShouldChase(IEnemy enemy)
    {
        var (offset, inSight) = sensePlayer.Execute(enemy);
        return inSight && Math.Abs(offset) > Orc.AttackDistance;
    }

    private bool CanAttack(IEnemy enemy) =>
        sensePlayer.Execute(enemy).InSight
        && !ShouldChase(enemy)
        && enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0;
}
