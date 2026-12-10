namespace Beacon.Core.Behaviors;

/// <summary>
/// Reacts to a hit (see <see cref="IEnemy.PendingKnockbackDirection"/>): plays Hurt once and is knocked back for a few
/// steps, then stands.
/// </summary>
public sealed class KnockbackBehavior : IBehaviorState
{
    /// <summary>Subpixels per fixed step of the kickback (about 1.5 px).</summary>
    public const int KnockbackSpeed = 383;

    /// <summary>Fixed steps the kickback lasts: about 12 px in all.</summary>
    public const int KnockbackSteps = 8;

    public void OnStateEnter(IEnemy enemy)
    {
        enemy.Play(EnemyAnimations.Hurt, loops: false);
        enemy.Velocity.X = enemy.PendingKnockbackDirection * KnockbackSpeed;
        enemy.KnockbackStepsLeft = KnockbackSteps;
        enemy.PendingKnockbackDirection = 0;
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        if (enemy.KnockbackStepsLeft > 0 && --enemy.KnockbackStepsLeft == 0)
        {
            enemy.Velocity.X = 0;
        }
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
