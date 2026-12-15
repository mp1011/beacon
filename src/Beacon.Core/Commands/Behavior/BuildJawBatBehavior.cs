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

    public EnemyBehaviorState Execute()
    {
        var idle = new EnemyBehaviorState(hoverBehavior);
        var chase = new EnemyBehaviorState(flyingChaseBehavior);
        var bite = new EnemyBehaviorState(jawBatBiteBehavior);
        var bump = new EnemyBehaviorState(bumpBehavior);
        var recover = new EnemyBehaviorState(recoverBehavior);
        var hurt = new EnemyBehaviorState(bumpBehavior);
        var dead = new EnemyBehaviorState(deathBehavior);

        idle.Transitions.Add(new BehaviorTransition(Next: chase, Condition: PlayerInRange, Priority: 0));
        idle.Transitions.Add(new BehaviorTransition(Next: bump, Condition: HitFloor, Priority: 2));
        chase.Transitions.Add(
            new BehaviorTransition(Next: idle, Condition: enemy => !PlayerInRange(enemy), Priority: 0)
        );
        chase.Transitions.Add(new BehaviorTransition(Next: bite, Condition: canJawBatBite.Execute, Priority: 1));
        chase.Transitions.Add(new BehaviorTransition(Next: bump, Condition: HitFloor, Priority: 2));
        bite.Transitions.Add(new BehaviorTransition(Next: recover, Condition: isJawBatBiteOver.Execute, Priority: 0));
        bite.Transitions.Add(new BehaviorTransition(Next: bump, Condition: HitAnyTile, Priority: 1));
        bump.Transitions.Add(new BehaviorTransition(Next: recover, Condition: BumpOver, Priority: 0));
        recover.Transitions.Add(new BehaviorTransition(Next: idle, Condition: Recovered, Priority: 0));

        hurt.Transitions.Add(new BehaviorTransition(Next: recover, Condition: BumpOver, Priority: 0));

        foreach (var state in new[] { idle, chase, bite, bump, recover, hurt })
        {
            state.Transitions.Add(new BehaviorTransition(Next: hurt, Condition: WasHit, Priority: HurtPriority));
            state.Transitions.Add(new BehaviorTransition(Next: dead, Condition: HasDied, Priority: DeathPriority));
        }

        return idle;
    }

    private bool PlayerInRange(IEnemy enemy) => sensePlayer.Execute(enemy).InSight;

    private static bool HitFloor(IEnemy enemy) => enemy.Collision.IsGrounded;

    private static bool HitAnyTile(IEnemy enemy) =>
        enemy.Collision.IsGrounded || enemy.Collision.HitWall || enemy.Collision.HitCeiling;

    private static bool WasHit(IEnemy enemy) => enemy.PendingKnockbackDirection != 0;

    private static bool HasDied(IEnemy enemy) => enemy.IsDead();

    private static bool BumpOver(IEnemy enemy) => enemy.IsOver(EnemyAnimations.Hurt);

    /// <summary>It has climbed to its target, or a ceiling stops it short.</summary>
    private static bool Recovered(IEnemy enemy) =>
        enemy.Position.Y <= ((ITargetSeeker)enemy).TargetPosition.Y || enemy.Collision.HitCeiling;
}
