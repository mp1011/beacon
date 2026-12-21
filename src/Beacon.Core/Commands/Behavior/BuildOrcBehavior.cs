namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// The orc's state machine; returns its initial state. Idle until the player is in sight, chase them to the attack
/// distance (a wall just stops it), then swing if it has the stamina for <see cref="EnemyActions.Attack"/>. A swing is not interrupted by the player leaving. After one it goes on
/// idling or chasing in cooling states, which cannot swing until the cooldown runs out. A hit interrupts anything,
/// including an earlier hit, and outlasts any cooldown, so none carries past it. With no health left it dies, from any state and for good.
/// </summary>
[ExceedsDependencyLimit("One per state of the orc's machine, plus the sensing its conditions need.")]
public sealed class BuildOrcBehavior(
    IdleBehavior idleBehavior,
    ChaseBehavior chaseBehavior,
    MeleeAttackBehavior meleeAttackBehavior,
    KnockbackBehavior knockbackBehavior,
    DeathBehavior deathBehavior,
    SensePlayer sensePlayer)
{
    private const int RestPriority = 0;
    private const int ChasePriority = 1;
    private const int AttackPriority = 2;
    private const int HurtPriority = 3;
    private const int DeathPriority = 4;

    public EnemyBehaviorState<Orc> Execute()
    {
        var idle = new EnemyBehaviorState<Orc>(idleBehavior);
        var chase = new EnemyBehaviorState<Orc>(chaseBehavior);
        var attack = new EnemyBehaviorState<Orc>(meleeAttackBehavior, staminaAction: EnemyActions.Attack);
        var hurt = new EnemyBehaviorState<Orc>(knockbackBehavior);
        var coolingIdle = new EnemyBehaviorState<Orc>(new CooldownBehavior<Orc>(idleBehavior));
        var coolingChase = new EnemyBehaviorState<Orc>(new CooldownBehavior<Orc>(chaseBehavior));
        var dead = new EnemyBehaviorState<Orc>(deathBehavior);

        Add(from: idle, to: attack, condition: CanAttack, AttackPriority);
        Add(from: idle, to: chase, condition: ShouldChase, ChasePriority);

        Add(from: chase, to: attack, condition: CanAttack, AttackPriority);
        Add(from: chase, to: idle, condition: enemy => !ShouldChase(enemy), RestPriority);

        Add(
            from: attack,
            to: coolingChase,
            condition: enemy => SwingIsOver(enemy) && ShouldChase(enemy),
            ChasePriority
        );
        Add(from: attack, to: coolingIdle, condition: SwingIsOver, RestPriority);

        Add(
            from: coolingIdle,
            to: coolingChase,
            condition: enemy => !HasCooledDown(enemy) && ShouldChase(enemy),
            ChasePriority
        );
        Add(
            from: coolingChase,
            to: coolingIdle,
            condition: enemy => !HasCooledDown(enemy) && !ShouldChase(enemy),
            RestPriority
        );

        foreach (var cooling in new[] { coolingIdle, coolingChase })
        {
            Add(
                from: cooling,
                to: attack,
                condition: enemy => HasCooledDown(enemy) && CanAttack(enemy),
                AttackPriority
            );
            Add(
                from: cooling,
                to: chase,
                condition: enemy => HasCooledDown(enemy) && ShouldChase(enemy),
                ChasePriority
            );
            Add(from: cooling, to: idle, condition: HasCooledDown, RestPriority);
        }

        Add(from: hurt, to: chase, condition: enemy => HasRecovered(enemy) && ShouldChase(enemy), ChasePriority);
        Add(from: hurt, to: idle, condition: HasRecovered, RestPriority);

        foreach (var state in new[] { idle, chase, attack, hurt, coolingIdle, coolingChase })
        {
            Add(from: state, to: hurt, condition: enemy => enemy.PendingKnockbackDirection != 0, HurtPriority);
            Add(from: state, to: dead, condition: enemy => enemy.IsDead(), DeathPriority);
        }

        return idle;
    }

    private static void Add(EnemyBehaviorState<Orc> from, EnemyBehaviorState<Orc> to, Func<Orc, bool> condition, int priority) =>
        from.Transitions.Add(new BehaviorTransition<Orc>(Next: to, condition, priority));

    private static bool SwingIsOver(Orc enemy) => enemy.IsOver(EnemyAnimations.Attack);

    private static bool HasCooledDown(Orc enemy) => enemy.AttackCooldownStepsLeft == 0;

    private static bool HasRecovered(Orc enemy) => enemy.KnockbackStepsLeft == 0 && enemy.IsOver(EnemyAnimations.Hurt);

    private bool ShouldChase(Orc enemy)
    {
        var (offset, inSight) = sensePlayer.Execute(enemy);
        return inSight && Math.Abs(offset) > enemy.AttackDistance;
    }

    private bool CanAttack(Orc enemy) =>
        sensePlayer.Execute(enemy).InSight
        && !ShouldChase(enemy)
        && enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0;
}
