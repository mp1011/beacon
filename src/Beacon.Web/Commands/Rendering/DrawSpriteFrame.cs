namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws one sprite frame of a body 1:1, placed by <see cref="PlaceSpriteFrame"/>, with its heat-mapped copy of the hurt
/// flash's hue over it at the flash's strength. The art is opaque or clear, so that blends each pixel towards its heat colour. Needs an
/// active camera.
/// </summary>
public sealed class DrawSpriteFrame(SpriteTextures textures, PlaceSpriteFrame placeSpriteFrame)
{
    public void Execute(
        IPositioned body,
        SpriteSheet sheet,
        SpriteFrame frame,
        bool mirrored,
        float flashStrength,
        int flashHue,
        PixelPoint offset = default)
    {
        var source = frame.SourceRegion(mirrored);
        var target = placeSpriteFrame.Execute(body, frame, mirrored, offset);
        var sourceRectangle = new Rectangle(source.X, source.Y, source.Width, source.Height);
        var destination = new Rectangle(target.X, target.Y, target.Width, target.Height);
        Draw(textures.ByImage[sheet.Image], sourceRectangle, destination, alpha: byte.MaxValue);
        if (flashStrength > 0f)
        {
            var alpha = (byte)MathF.Round(flashStrength * byte.MaxValue);
            Draw(textures.HeatByImage[sheet.Image][flashHue], sourceRectangle, destination, alpha);
        }
    }

    private static void Draw(Texture2D texture, Rectangle source, Rectangle destination, byte alpha) =>
        Raylib.DrawTexturePro(
            texture,
            source,
            dest: destination,
            origin: Vector2.Zero,
            rotation: 0f,
            tint: new Color(r: byte.MaxValue, g: byte.MaxValue, b: byte.MaxValue, a: alpha)
        );
}
