namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Bounces a player who has come down on an orc: up, and away from its centre (backwards if dead centre), until they
/// land. Coming down on it again before then bounces them the other way, so a wall cannot keep them there. A stomp
/// deducts <see cref="Player.StompDamage"/> and starts the hurt flash, but never puts the orc into its hurt state; a
/// flashing orc takes nothing. A dead orc is not stomped.
/// </summary>
public sealed class StompEnemy(Player player, DamageEnemy damageEnemy)
{
    public void Execute(Orc orc)
    {
        if (orc.IsDead() || !IsOnTheOrc(orc))
        {
            return;
        }

        player.BounceOffStomped(orc.BoxCentreX);

        if (orc.Sprite.HurtFlashStepsLeft == 0)
        {
            damageEnemy.Execute(enemy: orc, baseDamage: player.StompDamage);
            orc.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        }
    }

    // Separating the bodies leaves a player who came down on the orc resting exactly on its head.
    private bool IsOnTheOrc(Orc orc) =>
        player.Velocity.Y >= 0 && player.BoxBottom == orc.BoxTop
        && player.BoxLeft < orc.BoxRight && orc.BoxLeft < player.BoxRight;
}
