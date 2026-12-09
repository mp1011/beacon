namespace Beacon.Core.Commands.Animation;

/// <summary>
/// When the shown frame of the player's attack has a secondary hitbox touching the orc's main hitbox, the orc plays its
/// Hurt animation from the start and is knocked back, away from the player. A swing hurts the orc once, however many
/// steps it overlaps: the player remembers it (see <see cref="Player.AttackHitRegistered"/>). Bodies touching with no
/// attack do nothing.
/// </summary>
public sealed class HitOrcWithPlayerAttack(Player player, ActorSprite playerSprite, Orc orc, PlaceSecondaryHitbox placeSecondaryHitbox)
{
    /// <summary>Subpixels per fixed step of the kickback (about 1.5 px).</summary>
    public const int KnockbackSpeed = 383;

    /// <summary>Fixed steps the kickback lasts: about 12 px in all.</summary>
    public const int KnockbackSteps = 8;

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
        if (placeSecondaryHitbox.Execute(player, frames[playerSprite.Frame], mirrored) is not { } attack || !Overlaps(attack))
        {
            return;
        }

        player.AttackHitRegistered = true;
        var sprite = orc.Sprite;
        sprite.Animation = OrcAnimations.Hurt;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        sprite.Loops = false;
        sprite.HoldFrame = null;
        sprite.Finished = false;

        var away = orc.BoxCentreX >= player.BoxCentreX ? 1 : -1;
        orc.Velocity.X = away * KnockbackSpeed;
        orc.KnockbackStepsLeft = KnockbackSteps;
    }

    private bool Overlaps(PixelRect box) =>
        box.X < orc.BoxRight && orc.BoxLeft < box.X + box.Width
        && box.Y < orc.BoxBottom && orc.BoxTop < box.Y + box.Height;
}
