namespace Beacon.Core.Behaviors;

/// <summary>
/// Recoils, from a solid tile or a hit: plays Hurt once and bounces straight up. It does no damage and no flash itself; a
/// hit does those before the state is entered (see <see cref="HitJawBatWithPlayerAttack"/>).
/// </summary>
public sealed class BumpBehavior : IBehaviorState
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.Play(EnemyAnimations.Hurt, loops: false);
        enemy.PendingKnockbackDirection = 0;
        enemy.Velocity.X = 0;
        enemy.Velocity.Y = -JawBat.BumpBounce;
    }

    public void OnStateUpdate(IEnemy enemy)
    {
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
