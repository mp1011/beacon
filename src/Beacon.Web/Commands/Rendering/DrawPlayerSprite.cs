namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the player's current animation frame, placed by <see cref="PlaceSpriteFrame"/> and mirrored while they face
/// left (a turn is mirrored by the facing it started from). Needs an active camera.
/// </summary>
public sealed class DrawPlayerSprite(Player player, ActorSprite sprite, SpriteTextures textures, PlaceSpriteFrame placeSpriteFrame)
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
        var source = frame.SourceRegion(mirrored);
        var target = placeSpriteFrame.Execute(player, frame, mirrored);
        Raylib.DrawTexturePro(
            textures.ByImage[sheet.Image],
            new Rectangle(source.X, source.Y, source.Width, source.Height),
            new Rectangle(target.X, target.Y, target.Width, target.Height),
            Vector2.Zero,
            0f,
            Color.White);
    }
}
