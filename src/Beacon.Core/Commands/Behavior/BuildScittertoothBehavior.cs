namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// The Scittertooth's state machine; returns its initial state. Idle stands and paces (see <see cref="PaceBehavior"/>) until the player is in sight, then chases them (see <see cref="ScittertoothChaseBehavior"/>) until they are not.
/// From either it bites (standing still but for a short lunge, see <see cref="ScittertoothBiteBehavior"/>) when the player is in bite range (see <see cref="IsPlayerInBiteRange"/>, which
/// needs no sight) and it has the stamina for <see cref="EnemyActions.Attack"/>. After a bite played to its end it goes on pacing or chasing in cooling states, which cannot bite until the cooldown runs out.
/// It is hurt (recoils) when a hit on its weak spot leaves a pending knockback, which interrupts anything, a bite included,
/// goes back to Idle once recovered, and dies, from any state and for good, with no health left. From Idle and Chase, and from the cooling states once cooled down, it shoots a fireball (standing still, see <see cref="FireballBehavior"/>) when <see cref="CanFireball"/> holds and it has the stamina for <see cref="EnemyActions.Fireball"/>; a shot played to its end goes on in the cooling states too, and a hit on the weak spot interrupts it as it does a bite.
/// </summary>
[ExceedsDependencyLimit("One per state of the machine.")]
public sealed class BuildScittertoothBehavior(
    PaceBehavior paceBehavior,
    ScittertoothChaseBehavior chaseBehavior,
    ScittertoothBiteBehavior biteBehavior,
    SensePlayer sensePlayer,
    IsPlayerInBiteRange isPlayerInBiteRange,
    FireballBehavior fireballBehavior,
    CanFireball canFireball,
    KnockbackBehavior knockbackBehavior,
    DeathBehavior deathBehavior)
{
    private const int RestPriority = 0;
    private const int ChasePriority = 1;
    private const int FireballPriority = 2;
    private const int BitePriority = 3;
    private const int HurtPriority = 4;
    private const int DeathPriority = 5;

    public EnemyBehaviorState<Scittertooth> Execute()
    {
        var idle = new EnemyBehaviorState<Scittertooth>(paceBehavior);
        var chase = new EnemyBehaviorState<Scittertooth>(chaseBehavior);
        var bite = new EnemyBehaviorState<Scittertooth>(biteBehavior, staminaAction: EnemyActions.Attack);
        var fireball = new EnemyBehaviorState<Scittertooth>(fireballBehavior, staminaAction: EnemyActions.Fireball);
        var hurt = new EnemyBehaviorState<Scittertooth>(knockbackBehavior);
        var coolingIdle = new EnemyBehaviorState<Scittertooth>(new CooldownBehavior<Scittertooth>(paceBehavior));
        var coolingChase = new EnemyBehaviorState<Scittertooth>(new CooldownBehavior<Scittertooth>(chaseBehavior));
        var dead = new EnemyBehaviorState<Scittertooth>(deathBehavior);

        Add(from: idle, to: bite, condition: CanBite, BitePriority);
        Add(from: idle, to: fireball, condition: canFireball.Execute, FireballPriority);
        Add(from: idle, to: chase, condition: PlayerInSight, ChasePriority);

        Add(from: chase, to: bite, condition: CanBite, BitePriority);
        Add(from: chase, to: fireball, condition: canFireball.Execute, FireballPriority);
        Add(from: chase, to: idle, condition: enemy => !PlayerInSight(enemy), RestPriority);

        Add(
            from: bite,
            to: coolingChase,
            condition: enemy => BiteIsOver(enemy) && PlayerInSight(enemy),
            ChasePriority
        );
        Add(from: bite, to: coolingIdle, condition: BiteIsOver, RestPriority);

        Add(
            from: fireball,
            to: coolingChase,
            condition: enemy => BiteIsOver(enemy) && PlayerInSight(enemy),
            ChasePriority
        );
        Add(from: fireball, to: coolingIdle, condition: BiteIsOver, RestPriority);

        Add(
            from: coolingIdle,
            to: coolingChase,
            condition: enemy => !HasCooledDown(enemy) && PlayerInSight(enemy),
            ChasePriority
        );
        Add(
            from: coolingChase,
            to: coolingIdle,
            condition: enemy => !HasCooledDown(enemy) && !PlayerInSight(enemy),
            RestPriority
        );

        foreach (var cooling in new[] { coolingIdle, coolingChase })
        {
            Add(
                from: cooling,
                to: bite,
                condition: enemy => HasCooledDown(enemy) && CanBite(enemy),
                BitePriority
            );
            Add(
                from: cooling,
                to: fireball,
                condition: enemy => HasCooledDown(enemy) && canFireball.Execute(enemy),
                FireballPriority
            );
            Add(
                from: cooling,
                to: chase,
                condition: enemy => HasCooledDown(enemy) && PlayerInSight(enemy),
                ChasePriority
            );
            Add(from: cooling, to: idle, condition: HasCooledDown, RestPriority);
        }

        Add(from: hurt, to: idle, condition: HasRecovered, RestPriority);

        foreach (var state in new[] { idle, chase, bite, fireball, hurt, coolingIdle, coolingChase })
        {
            Add(from: state, to: hurt, condition: enemy => enemy.PendingKnockbackDirection != 0, HurtPriority);
            Add(from: state, to: dead, condition: enemy => enemy.IsDead(), DeathPriority);
        }

        return idle;
    }

    private static void Add(
        EnemyBehaviorState<Scittertooth> from,
        EnemyBehaviorState<Scittertooth> to,
        Func<Scittertooth, bool> condition,
        int priority) =>
        from.Transitions.Add(new BehaviorTransition<Scittertooth>(Next: to, condition, priority));

    private bool PlayerInSight(Scittertooth enemy) => sensePlayer.Execute(enemy).InSight;

    private bool CanBite(Scittertooth enemy) =>
        isPlayerInBiteRange.Execute(enemy) && enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0;

    private static bool BiteIsOver(Scittertooth enemy) => enemy.IsOver(EnemyAnimations.Attack);

    private static bool HasCooledDown(Scittertooth enemy) => enemy.AttackCooldownStepsLeft == 0;

    private static bool HasRecovered(Scittertooth enemy) =>
        enemy.KnockbackStepsLeft == 0 && enemy.IsOver(EnemyAnimations.Hurt);
}
