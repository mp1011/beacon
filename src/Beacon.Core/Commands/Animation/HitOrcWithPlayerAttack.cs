namespace Beacon.Core.Commands.Animation;

/// <summary>
/// When the shown frame of the player's attack has a secondary hitbox touching the orc's main hitbox, the hit is recorded on the orc,
/// to be knocked back away from the player (see <see cref="KnockbackBehavior"/>). A swing hurts the orc once, however
/// many steps it overlaps: the player remembers it (see <see cref="Player.AttackHitRegistered"/>). Bodies touching with
/// no attack do nothing.
/// </summary>
public sealed class HitOrcWithPlayerAttack(Player player, ActorSprite playerSprite, Orc orc, PlaceSecondaryHitbox placeSecondaryHitbox)
{
    public void Execute()
    {
        if (player.AttackHitRegistered || playerSprite.Animation is not (PlayerAnimations.Attack or PlayerAnimations.CrouchAttack))
        {
            return;
        }

        var frames = playerSprite.Frames;
        if (playerSprite.Frame >= frames.Count)
        {
            return;
        }

        var mirrored = playerSprite.MirrorOverride ?? player.FacingLeft;
        if (placeSecondaryHitbox.Execute(
            body: player,
            frames[playerSprite.Frame],
            mirrored
        ) is not { } attack || !Overlaps(attack))
        {
            return;
        }

        player.AttackHitRegistered = true;
        orc.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        orc.PendingKnockbackDirection = orc.BoxCentreX >= player.BoxCentreX ? 1 : -1;
    }

    private bool Overlaps(PixelRect box) =>
        box.X < orc.BoxRight && orc.BoxLeft < box.X + box.Width
        && box.Y < orc.BoxBottom && orc.BoxTop < box.Y + box.Height;
}
