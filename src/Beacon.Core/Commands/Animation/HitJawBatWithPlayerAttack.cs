namespace Beacon.Core.Commands.Animation;

/// <summary>
/// <see cref="HitOrcWithPlayerAttack"/> for a JawBat: when the shown frame of the player's attack has a damage hitbox
/// touching its body, it loses <see cref="Player.DamageStrength"/> (scaled, see <see cref="DamageEnemy"/>), starts the hurt flash and goes into its hurt state
/// (every hit hurts it; it has no weak spot). A swing hits each enemy once (see <see cref="Player.EnemiesHitBySwing"/>).
/// A JawBat that is dead, or still flashing from an earlier hit, cannot be hit.
/// </summary>
public sealed class HitJawBatWithPlayerAttack(
    Player player,
    ActorSprite playerSprite,
    PlaceFrameHitbox placeFrameHitbox,
    DamageEnemy damageEnemy
)
{
    public void Execute(JawBat jawBat)
    {
        if (jawBat.IsDead() || jawBat.Sprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        if (player.EnemiesHitBySwing.Contains(jawBat)
            || placeFrameHitbox.PlayerAttack(player, playerSprite) is not { } attack
            || !jawBat.Overlaps(attack))
        {
            return;
        }

        player.EnemiesHitBySwing.Add(jawBat);
        damageEnemy.Execute(enemy: jawBat, baseDamage: player.DamageStrength);
        jawBat.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        jawBat.PendingKnockbackDirection = jawBat.BoxCentreX >= player.BoxCentreX ? 1 : -1;
    }
}
