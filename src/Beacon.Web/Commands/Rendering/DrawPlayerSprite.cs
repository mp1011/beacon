namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the player's current animation frame, mirrored while they face left (a turn is mirrored by the facing it
/// started from). Needs an active camera.
/// </summary>
public sealed class DrawPlayerSprite(Player player, ActorSprite sprite, DrawSpriteFrame drawSpriteFrame)
{
    public void Execute()
    {
        var frames = sprite.Frames;
        if (frames.Count == 0 || sprite.SheetOf(sprite.Animation) is not { } sheet)
        {
            return;
        }

        var frame = frames[sprite.Frame];
        var mirrored = sprite.MirrorOverride ?? player.FacingLeft;
        drawSpriteFrame.Execute(
            body: player,
            sheet,
            frame,
            mirrored,
            flashStrength: sprite.HurtFlashStrength,
            flashHue: sprite.HurtFlashHue
        );
    }
}
