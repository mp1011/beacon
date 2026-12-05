namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the player's current animation frame, placed by <see cref="PlaceSpriteFrame"/>. Needs an active camera.</summary>
public sealed class DrawPlayerSprite(Player player, PlayerSprite sprite, SpriteTextures textures, PlaceSpriteFrame placeSpriteFrame)
{
    public void Execute()
    {
        var frames = sprite.Frames;
        if (frames.Count == 0)
        {
            return;
        }

        var frame = frames[sprite.Frame];
        var target = placeSpriteFrame.Execute(player, frame);
        Raylib.DrawTexturePro(
            textures.Hero,
            new Rectangle(frame.Region.X, frame.Region.Y, frame.Region.Width, frame.Region.Height),
            new Rectangle(target.X, target.Y, target.Width, target.Height),
            Vector2.Zero,
            0f,
            Color.White);
    }
}
