namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where one of a frame's optional hitboxes is in the world for a body, or null if the frame has none. It is placed and
/// mirrored as <see cref="PlaceSpriteFrame"/> draws the art, so it stays on the pixels it was marked on.
/// </summary>
public sealed class PlaceFrameHitbox(PlaceSpriteFrame placeSpriteFrame)
{
    /// <param name="hitbox">The frame's <see cref="SpriteFrame.DamageHitbox"/> or <see cref="SpriteFrame.WeakspotHitbox"/>.</param>
    public PixelRect? Execute(IBounded body, SpriteFrame frame, PixelRect? hitbox, bool mirrored = false)
    {
        if (hitbox is not { } box)
        {
            return null;
        }

        var art = placeSpriteFrame.Execute(body, frame, mirrored);
        return new PixelRect(
            X: art.X + (mirrored ? art.Width - box.X - box.Width : box.X),
            Y: art.Y + box.Y,
            box.Width,
            box.Height
        );
    }
}

/// <summary>The player's attack hitbox, shared by what the attack can hit.</summary>
public static class PlayerAttackHitbox
{
    /// <summary>The damage hitbox of the shown frame of the player's attack, or null if they are not attacking or it has none.</summary>
    public static PixelRect? PlayerAttack(this PlaceFrameHitbox placeFrameHitbox, Player player, ActorSprite playerSprite)
    {
        if (playerSprite.Animation is not (PlayerAnimations.Attack or PlayerAnimations.CrouchAttack)
            || playerSprite.Frame >= playerSprite.Frames.Count)
        {
            return null;
        }

        var frame = playerSprite.Frames[playerSprite.Frame];
        return placeFrameHitbox.Execute(
            body: player,
            frame,
            hitbox: frame.DamageHitbox,
            mirrored: playerSprite.MirrorOverride ?? player.FacingLeft
        );
    }
}
