namespace Beacon.Core.Commands.Animation;

/// <summary>
/// When the shown frame of the player's attack has a damage hitbox touching the orc's main or weakspot hitbox, the orc is
/// hit. A swing hits once, however many steps it overlaps: the player remembers it (see
/// <see cref="Player.EnemiesHitBySwing"/>). Bodies touching with no attack do nothing. A hit deducts
/// <see cref="Player.DamageStrength"/> (scaled, see <see cref="DamageEnemy"/>) and starts the hurt flash. It also puts the orc into its hurt state, knocked back
/// away from the player (see <see cref="KnockbackBehavior"/>), if it touches the weak spot, and otherwise with a chance
/// of <see cref="Orc.PainChance"/>. An orc that is dead, or still flashing from an earlier hit, cannot be hit; a swing
/// still out when the flash ends can.
/// </summary>
[ExceedsDependencyLimit("The player and its sprite, the hitbox placement, the pain roll and the damage dealt.")]
public sealed class HitOrcWithPlayerAttack(
    Player player,
    ActorSprite playerSprite,
    PlaceFrameHitbox placeFrameHitbox,
    Random random,
    DamageEnemy damageEnemy
)
{
    public void Execute(Orc orc)
    {
        if (orc.IsDead() || orc.Sprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        if (player.EnemiesHitBySwing.Contains(orc) || placeFrameHitbox.PlayerAttack(player, playerSprite) is not { } attack)
        {
            return;
        }

        var hitsWeakspot = HitsWeakspot(orc, attack);
        var body = new PixelRect(X: orc.BoxLeft, Y: orc.BoxTop, orc.Width, orc.Height);
        if (!hitsWeakspot && !Overlaps(attack, target: body))
        {
            return;
        }

        player.EnemiesHitBySwing.Add(orc);
        damageEnemy.Execute(enemy: orc, baseDamage: player.DamageStrength);
        orc.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        if (hitsWeakspot || random.NextDouble() < orc.PainChance)
        {
            orc.PendingKnockbackDirection = orc.BoxCentreX >= player.BoxCentreX ? 1 : -1;
        }
    }

    private bool HitsWeakspot(Orc orc, PixelRect attack)
    {
        var sprite = orc.Sprite;
        var frames = sprite.Frames;
        return sprite.Frame < frames.Count
            && placeFrameHitbox.Execute(
                body: orc,
                frames[sprite.Frame],
                hitbox: frames[sprite.Frame].WeakspotHitbox,
                mirrored: orc.FacingLeft
            ) is { } weakspot
            && Overlaps(attack, target: weakspot);
    }

    private static bool Overlaps(PixelRect attack, PixelRect target) =>
        attack.X < target.X + target.Width && target.X < attack.X + attack.Width
        && attack.Y < target.Y + target.Height && target.Y < attack.Y + attack.Height;
}
