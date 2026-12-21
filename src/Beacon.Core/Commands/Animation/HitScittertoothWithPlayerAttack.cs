namespace Beacon.Core.Commands.Animation;

/// <summary>
/// <see cref="HitOrcWithPlayerAttack"/> for a Scittertooth: when the shown frame of the player's attack has a damage
/// hitbox touching its body or weak spot, it loses <see cref="Player.DamageStrength"/> (scaled, see <see cref="DamageEnemy"/>)
/// and starts the hurt flash. Only a hit on the weak spot puts it into its hurt state, recoiling away from the player;
/// there is no pain chance. A swing hits each enemy once (see <see cref="Player.EnemiesHitBySwing"/>). One that is dead,
/// or still flashing from an earlier hit, cannot be hit.
/// </summary>
public sealed class HitScittertoothWithPlayerAttack(
    Player player,
    ActorSprite playerSprite,
    PlaceFrameHitbox placeFrameHitbox,
    DamageEnemy damageEnemy
)
{
    public void Execute(Scittertooth scittertooth)
    {
        if (scittertooth.IsDead() || scittertooth.Sprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        if (player.EnemiesHitBySwing.Contains(scittertooth)
            || placeFrameHitbox.PlayerAttack(player, playerSprite) is not { } attack)
        {
            return;
        }

        var hitsWeakspot = HitsWeakspot(scittertooth, attack);
        if (!hitsWeakspot && !scittertooth.Overlaps(attack))
        {
            return;
        }

        player.EnemiesHitBySwing.Add(scittertooth);
        damageEnemy.Execute(enemy: scittertooth, baseDamage: player.DamageStrength);
        scittertooth.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        if (hitsWeakspot)
        {
            scittertooth.PendingKnockbackDirection = scittertooth.BoxCentreX >= player.BoxCentreX ? 1 : -1;
        }
    }

    private bool HitsWeakspot(Scittertooth scittertooth, PixelRect attack)
    {
        var sprite = scittertooth.Sprite;
        var frames = sprite.Frames;
        return sprite.Frame < frames.Count
            && placeFrameHitbox.Execute(
                body: scittertooth,
                frames[sprite.Frame],
                hitbox: frames[sprite.Frame].WeakspotHitbox,
                mirrored: scittertooth.FacingLeft
            ) is { } weakspot
            && attack.X < weakspot.X + weakspot.Width && weakspot.X < attack.X + attack.Width
            && attack.Y < weakspot.Y + weakspot.Height && weakspot.Y < attack.Y + attack.Height;
    }
}
