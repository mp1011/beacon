namespace Beacon.Core.Commands.Animation;

/// <summary>
/// <see cref="HurtPlayerWithOrcAttack"/> for the JawBat: when the shown frame of its attack has a damage hitbox touching
/// the player's main hitbox, the player loses <see cref="JawBat.BiteDamage"/> and plays Hurt with the flash. A bite hurts
/// once, and not a player still flashing from an earlier hit. A JawBat just hit does not land its bite, nor does a dead one.
/// </summary>
[ExceedsDependencyLimit("Both combatants, the player's sprite and health, and the placing of the hitbox.")]
public sealed class HurtPlayerWithJawBatBite(Player player, ActorSprite playerSprite, JawBat jawBat, PlaceFrameHitbox placeFrameHitbox, PlayerVitals vitals)
{
    public void Execute()
    {
        var sprite = jawBat.Sprite;
        if (jawBat.IsDead() || jawBat.PendingKnockbackDirection != 0 || playerSprite.HurtFlashStepsLeft > 0 || jawBat.AttackHitRegistered
            || sprite.Animation != EnemyAnimations.Attack || sprite.Frame >= sprite.Frames.Count)
        {
            return;
        }

        var frame = sprite.Frames[sprite.Frame];
        if (placeFrameHitbox.Execute(body: jawBat, frame, hitbox: frame.DamageHitbox, mirrored: jawBat.FacingLeft)
            is not { } bite || !player.Overlaps(bite))
        {
            return;
        }

        jawBat.AttackHitRegistered = true;
        vitals.ChangeHealth(-JawBat.BiteDamage);
        playerSprite.Animation = PlayerAnimations.Hurt;
        playerSprite.Frame = 0;
        playerSprite.StepsOnFrame = 0;
        playerSprite.Loops = false;
        playerSprite.HoldFrame = null;
        playerSprite.Finished = false;
        playerSprite.MirrorOverride = null;
        playerSprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
    }
}
