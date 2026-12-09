namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the orc's current animation frame 1:1 (mirrored while it faces left), placed by <see cref="PlaceSpriteFrame"/>. Needs an active camera.</summary>
public sealed class DrawOrcSprite(Orc orc, SpriteTextures textures, PlaceSpriteFrame placeSpriteFrame)
{
    public void Execute()
    {
        var sprite = orc.Sprite;
        var frames = sprite.Frames;
        if (frames.Count == 0 || sprite.SheetOf(sprite.Animation) is not { } sheet)
        {
            return;
        }

        var frame = frames[sprite.Frame];
        var source = frame.SourceRegion(orc.FacingLeft);
        var target = placeSpriteFrame.Execute(orc, frame, orc.FacingLeft);
        Raylib.DrawTexturePro(
            textures.ByImage[sheet.Image],
            new Rectangle(source.X, source.Y, source.Width, source.Height),
            new Rectangle(target.X, target.Y, target.Width, target.Height),
            Vector2.Zero,
            0f,
            Color.White);
    }
}
