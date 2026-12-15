namespace Beacon.Core.Commands.Animation;

/// <summary>
/// <see cref="HitOrcWithPlayerAttack"/> for the JawBat: when the shown frame of the player's attack has a damage hitbox
/// touching its body, it loses <see cref="Player.DamageStrength"/>, starts the hurt flash and goes into its hurt state
/// (every hit hurts it; it has no weak spot). A swing hits it once (see <see cref="Player.AttackHitJawBatRegistered"/>).
/// A JawBat that is dead, or still flashing from an earlier hit, cannot be hit.
/// </summary>
[ExceedsDependencyLimit("Both combatants, the player's sprite and the placing of the hitbox.")]
public sealed class HitJawBatWithPlayerAttack(Player player, ActorSprite playerSprite, JawBat jawBat, PlaceFrameHitbox placeFrameHitbox)
{
    public void Execute()
    {
        if (jawBat.IsDead() || jawBat.Sprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        if (player.AttackHitJawBatRegistered
            || playerSprite.Animation is not (PlayerAnimations.Attack or PlayerAnimations.CrouchAttack))
        {
            return;
        }

        var frames = playerSprite.Frames;
        if (playerSprite.Frame >= frames.Count)
        {
            return;
        }

        var frame = frames[playerSprite.Frame];
        var mirrored = playerSprite.MirrorOverride ?? player.FacingLeft;
        if (placeFrameHitbox.Execute(body: player, frame, hitbox: frame.DamageHitbox, mirrored) is not { } attack
            || !jawBat.Overlaps(attack))
        {
            return;
        }

        player.AttackHitJawBatRegistered = true;
        jawBat.ChangeHealth(-player.DamageStrength);
        jawBat.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        jawBat.PendingKnockbackDirection = jawBat.BoxCentreX >= player.BoxCentreX ? 1 : -1;
    }
}
