namespace Beacon.Core.Commands.Movement;

/// <summary>
/// <see cref="StompEnemy"/> for a Scittertooth: bounces a player who has come down on it, up and away from its centre,
/// deducting <see cref="Player.StompDamage"/> and starting the hurt flash, but never putting it into its hurt state. A
/// flashing Scittertooth takes nothing. A dead one is not stomped.
/// </summary>
public sealed class StompScittertooth(Player player, DamageEnemy damageEnemy)
{
    public void Execute(Scittertooth scittertooth)
    {
        if (scittertooth.IsDead() || !IsOnTheScittertooth(scittertooth))
        {
            return;
        }

        player.BounceOffStomped(scittertooth.BoxCentreX);

        if (scittertooth.Sprite.HurtFlashStepsLeft == 0)
        {
            damageEnemy.Execute(enemy: scittertooth, baseDamage: player.StompDamage);
            scittertooth.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        }
    }

    // Separating the bodies leaves a player who came down on it resting exactly on its head.
    private bool IsOnTheScittertooth(Scittertooth scittertooth) =>
        player.Velocity.Y >= 0 && player.BoxBottom == scittertooth.BoxTop
        && player.BoxLeft < scittertooth.BoxRight && scittertooth.BoxLeft < player.BoxRight;
}
