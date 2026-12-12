namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Loads the embedded sprite and tile sheet images into point-filtered textures, plus heat-mapped copies of each actor
/// sheet, one per hue of the hurt flash (see <see cref="MapHeatColor"/> and <see cref="RotateHue"/>). Needs the window to
/// be open and the sheets read.
/// </summary>
[ExceedsDependencyLimit("Loads actor sprites, their hurt copies and the tile sheet images.")]
public sealed class LoadSpriteTextures(
    OpenEmbeddedResource openEmbeddedResource,
    SpriteTextures textures,
    ActorSprite sprite,
    Orc orc,
    TileMap tileMap,
    MapHeatColor mapHeatColor,
    RotateHue rotateHue)
{
    public void Execute()
    {
        foreach (var sheet in sprite.Sheets.Concat(orc.Sprite.Sheets))
        {
            var image = Load(sheet.Image);
            textures.ByImage[sheet.Image] = Upload(image);
            textures.HeatByImage[sheet.Image] = UploadHeatCopies(image);
            Raylib.UnloadImage(image);
        }

        foreach (var sheet in tileMap.Sheets.Values)
        {
            var image = Load(sheet.Image);
            textures.ByImage[sheet.Image] = Upload(image);
            Raylib.UnloadImage(image);
        }
    }

    private Image Load(string name)
    {
        using var stream = openEmbeddedResource.Execute(name);
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);

        // The browser build has no file system holding our content, so the image is decoded from memory.
        return Raylib.LoadImageFromMemory(fileType: Path.GetExtension(name), fileData: bytes.ToArray());
    }

    private Texture2D[] UploadHeatCopies(Image image)
    {
        var copies = new Texture2D[ActorSprite.HurtFlashHues];
        for (var i = 0; i < copies.Length; i++)
        {
            var copy = Raylib.ImageCopy(image);
            ApplyHeatMap(image: ref copy, turns: (float)i / copies.Length);
            copies[i] = Upload(copy);
            Raylib.UnloadImage(copy);
        }

        return copies;
    }

    private void ApplyHeatMap(ref Image image, float turns)
    {
        Raylib.ImageFormat(ref image, newFormat: PixelFormat.UncompressedR8G8B8A8);
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                var color = Raylib.GetImageColor(image, x, y);

                // Most of a sheet is clear, and stays so.
                if (color.A == 0)
                {
                    continue;
                }

                var heat = rotateHue.Execute(mapHeatColor.Execute(color), turns);
                Raylib.ImageDrawPixel(dst: ref image, posX: x, posY: y, color: heat);
            }
        }
    }

    private static Texture2D Upload(Image image)
    {
        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        return texture;
    }
}
