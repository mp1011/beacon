namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of every projectile's animation (see <see cref="AdvanceActorAnimation"/>).</summary>
public sealed class AdvanceProjectileAnimations(EnemyRoster roster)
{
    public void Execute()
    {
        foreach (var projectile in roster.Projectiles)
        {
            new AdvanceActorAnimation(projectile.Sprite).Execute();
        }
    }
}
