namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws one sprite frame of a body 1:1, placed by <see cref="PlaceSpriteFrame"/>. Needs an active camera.</summary>
public sealed class DrawSpriteFrame(SpriteTextures textures, PlaceSpriteFrame placeSpriteFrame)
{
    public void Execute(IBounded body, SpriteSheet sheet, SpriteFrame frame, bool mirrored)
    {
        var source = frame.SourceRegion(mirrored);
        var target = placeSpriteFrame.Execute(body, frame, mirrored);
        Raylib.DrawTexturePro(
            textures.ByImage[sheet.Image],
            source: new Rectangle(source.X, source.Y, source.Width, source.Height),
            dest: new Rectangle(target.X, target.Y, target.Width, target.Height),
            origin: Vector2.Zero,
            rotation: 0f,
            tint: Color.White
        );
    }
}
