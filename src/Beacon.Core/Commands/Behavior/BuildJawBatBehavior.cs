namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// The JawBat's state machine; returns its initial state. It idles, hovering at home, until the player is in range,
/// flies after them until they leave it, and dives to bite them when close. A bite that reaches them ends with it
/// climbing away (Recover), then idling. Flying into the floor, or diving into any tile, bumps it: it recoils, then
/// recovers. Brushing a wall or ceiling while hovering or chasing does not. A hit interrupts anything, including an earlier hit, the
/// same way as a bump. With no health left it dies, from any state and for good.
/// </summary>
[ExceedsDependencyLimit("The graph names each state's behavior and each transition's condition.")]
public sealed class BuildJawBatBehavior(
    HoverBehavior hoverBehavior,
    FlyingChaseBehavior flyingChaseBehavior,
    JawBatBiteBehavior jawBatBiteBehavior,
    BumpBehavior bumpBehavior,
    RecoverBehavior recoverBehavior,
    DeathBehavior deathBehavior,
    SensePlayer sensePlayer,
    CanJawBatBite canJawBatBite,
    IsJawBatBiteOver isJawBatBiteOver)
{
    // Above every other transition, whose priorities are 0 to 2.
    private const int HurtPriority = 3;
    private const int DeathPriority = 4;

    public EnemyBehaviorState<JawBat> Execute()
    {
        var idle = new EnemyBehaviorState<JawBat>(hoverBehavior);
        var chase = new EnemyBehaviorState<JawBat>(flyingChaseBehavior);
        var bite = new EnemyBehaviorState<JawBat>(jawBatBiteBehavior);
        var bump = new EnemyBehaviorState<JawBat>(bumpBehavior);
        var recover = new EnemyBehaviorState<JawBat>(recoverBehavior);
        var hurt = new EnemyBehaviorState<JawBat>(bumpBehavior);
        var dead = new EnemyBehaviorState<JawBat>(deathBehavior);

        Add(from: idle, to: chase, condition: PlayerInRange, priority: 0);
        Add(from: idle, to: bump, condition: HitFloor, priority: 2);
        Add(from: chase, to: idle, condition: enemy => !PlayerInRange(enemy), priority: 0);
        Add(from: chase, to: bite, condition: canJawBatBite.Execute, priority: 1);
        Add(from: chase, to: bump, condition: HitFloor, priority: 2);
        Add(from: bite, to: recover, condition: isJawBatBiteOver.Execute, priority: 0);
        Add(from: bite, to: bump, condition: HitAnyTile, priority: 1);
        Add(from: bump, to: recover, condition: BumpOver, priority: 0);
        Add(from: recover, to: idle, condition: Recovered, priority: 0);

        Add(from: hurt, to: recover, condition: BumpOver, priority: 0);

        foreach (var state in new[] { idle, chase, bite, bump, recover, hurt })
        {
            Add(from: state, to: hurt, condition: WasHit, priority: HurtPriority);
            Add(from: state, to: dead, condition: HasDied, priority: DeathPriority);
        }

        return idle;
    }

    private static void Add(
        EnemyBehaviorState<JawBat> from,
        EnemyBehaviorState<JawBat> to,
        Func<JawBat, bool> condition,
        int priority
    ) => from.Transitions.Add(new BehaviorTransition<JawBat>(Next: to, condition, priority));

    private bool PlayerInRange(JawBat enemy) => sensePlayer.Execute(enemy).InSight;

    private static bool HitFloor(JawBat enemy) => enemy.Collision.IsGrounded;

    private static bool HitAnyTile(JawBat enemy) =>
        enemy.Collision.IsGrounded || enemy.Collision.HitWall || enemy.Collision.HitCeiling;

    private static bool WasHit(JawBat enemy) => enemy.PendingKnockbackDirection != 0;

    private static bool HasDied(JawBat enemy) => enemy.IsDead();

    private static bool BumpOver(JawBat enemy) => enemy.IsOver(EnemyAnimations.Hurt);

    /// <summary>It has climbed to its target, or a ceiling stops it short.</summary>
    private static bool Recovered(JawBat enemy) =>
        enemy.Position.Y <= enemy.TargetPosition.Y || enemy.Collision.HitCeiling;
}
