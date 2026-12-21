namespace Beacon.Core.Commands.Animation;

/// <summary>
/// A flying fireball touching the player's box explodes, and hurts them once for its <see cref="Projectile.Damage"/>: the
/// player plays the Hurt animation from the start. A player still flashing from an earlier hit loses no health, but the
/// fireball still explodes. An exploding one does nothing.
/// </summary>
public sealed class HurtPlayerWithFireball(Player player, ActorSprite playerSprite, PlayerVitals vitals)
{
    public void Execute(Projectile fireball)
    {
        if (fireball.IsExploding || !fireball.Overlaps(player))
        {
            return;
        }

        fireball.Explode();
        if (playerSprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        vitals.ChangeHealth(-fireball.Damage);
        playerSprite.StartHurt();
    }
}
