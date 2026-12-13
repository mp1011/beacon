namespace Beacon.Core.Commands.Animation;

/// <summary>
/// When the shown frame of the orc's attack has a damage hitbox touching the player's main hitbox, the player plays
/// the Hurt animation from the start. A swing hurts once, however many steps it overlaps: the orc remembers it (see
/// <see cref="Orc.AttackHitRegistered"/>). Bodies touching with no attack do nothing. An orc just hit does not land
/// its swing, nor does a dead one. The hit deducts <see cref="Orc.DamageStrength"/>. A player still flashing from an
/// earlier hit cannot be hit; a swing still out when the flash ends can.
/// </summary>
[ExceedsDependencyLimit("Both combatants, the player's sprite and health, and the placing of the hitbox.")]
public sealed class HurtPlayerWithOrcAttack(Player player, ActorSprite playerSprite, Orc orc, PlaceFrameHitbox placeFrameHitbox, PlayerVitals vitals)
{
    public void Execute()
    {
        if (orc.IsDead() || playerSprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        var sprite = orc.Sprite;
        if (orc.PendingKnockbackDirection != 0 || orc.AttackHitRegistered || sprite.Animation != EnemyAnimations.Attack || sprite.Finished)
        {
            return;
        }

        var frames = sprite.Frames;
        if (sprite.Frame >= frames.Count
            || placeFrameHitbox.Execute(
                body: orc,
                frames[sprite.Frame],
                hitbox: frames[sprite.Frame].DamageHitbox,
                mirrored: orc.FacingLeft
            ) is not { } attack
            || !Overlaps(attack))
        {
            return;
        }

        orc.AttackHitRegistered = true;
        vitals.ChangeHealth(-orc.DamageStrength);
        playerSprite.Animation = PlayerAnimations.Hurt;
        playerSprite.Frame = 0;
        playerSprite.StepsOnFrame = 0;
        playerSprite.Loops = false;
        playerSprite.HoldFrame = null;
        playerSprite.Finished = false;
        playerSprite.MirrorOverride = null;
        playerSprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
    }

    private bool Overlaps(PixelRect box) =>
        box.X < player.BoxRight && player.BoxLeft < box.X + box.Width
        && box.Y < player.BoxBottom && player.BoxTop < box.Y + box.Height;
}
