namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Loads the embedded sprite, tile and HUD sheet images into point-filtered textures, plus heat-mapped copies of each actor
/// sheet, one per hue of the hurt flash (see <see cref="MapHeatColor"/> and <see cref="RotateHue"/>), and copies of the HUD
/// image with faded hearts (see <see cref="FadeHeartRed"/>). Tile and Beacon sheets have their transparent colour cleared (see
/// <see cref="HideTransparentColor"/>). Needs the window to be open and the sheets read. Images already loaded are skipped,
/// so it can run again after more sheets are read.
/// </summary>
[ExceedsDependencyLimit("Loads actor sprites, their hurt copies and the tile and HUD sheet images.")]
public sealed class LoadSpriteTextures(
    OpenEmbeddedResource openEmbeddedResource,
    SpriteTextures textures,
    ActorSprite sprite,
    EnemyTemplates enemyTemplates,
    BeaconSheets beaconSheets,
    TileMap tileMap,
    MapHeatColor mapHeatColor,
    RotateHue rotateHue,
    FadeHeartRed fadeHeartRed,
    HideTransparentColor hideTransparentColor)
{
    public void Execute()
    {
        foreach (var sheet in sprite.Sheets.Concat(enemyTemplates.ByType.Values.SelectMany(template => template.Sheets)))
        {
            if (textures.ByImage.ContainsKey(sheet.Image))
            {
                continue;
            }

            var image = Load(sheet.Image);
            textures.ByImage[sheet.Image] = Upload(image);
            textures.HeatByImage[sheet.Image] = UploadHeatCopies(image);
            Raylib.UnloadImage(image);
        }

        // The Beacon is never hurt, so it has no heat-mapped copies.
        foreach (var sheet in beaconSheets.Sheets)
        {
            if (textures.ByImage.ContainsKey(sheet.Image))
            {
                continue;
            }

            var image = Load(sheet.Image);
            textures.ByImage[sheet.Image] = UploadRecolored(image, recolor: hideTransparentColor.Execute);
            Raylib.UnloadImage(image);
        }

        foreach (var sheet in tileMap.Sheets.Values)
        {
            if (textures.ByImage.ContainsKey(sheet.Image))
            {
                continue;
            }

            var image = Load(sheet.Image);
            textures.ByImage[sheet.Image] = UploadRecolored(image, recolor: hideTransparentColor.Execute);
            Raylib.UnloadImage(image);
        }

        if (textures.ByImage.ContainsKey(HudSheet.Image))
        {
            return;
        }

        var hud = Load(HudSheet.Image);
        textures.ByImage[HudSheet.Image] = Upload(hud);
        textures.FadedHeartHud = UploadFadedHeartCopies(hud);
        Raylib.UnloadImage(hud);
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
            var turns = (float)i / copies.Length;
            copies[i] = UploadRecolored(image, recolor: color => rotateHue.Execute(mapHeatColor.Execute(color), turns));
        }

        return copies;
    }

    // A heart with no hitpoints left is drawn as the empty one, so there is no all-black copy.
    private Texture2D[] UploadFadedHeartCopies(Image image)
    {
        var copies = new Texture2D[PlayerVitals.HitpointsPerHeart - 1];
        for (var i = 0; i < copies.Length; i++)
        {
            var missing = i + 1;
            Color Fade(Color color) => fadeHeartRed.Execute(color, missingHitpoints: missing);
            copies[i] = UploadRecolored(image, recolor: Fade);
        }

        return copies;
    }

    private static Texture2D UploadRecolored(Image image, Func<Color, Color> recolor)
    {
        var copy = Raylib.ImageCopy(image);
        Raylib.ImageFormat(image: ref copy, newFormat: PixelFormat.UncompressedR8G8B8A8);
        for (var y = 0; y < copy.Height; y++)
        {
            for (var x = 0; x < copy.Width; x++)
            {
                var color = Raylib.GetImageColor(image: copy, x, y);

                // Most of a sheet is clear, and stays so.
                if (color.A == 0)
                {
                    continue;
                }

                Raylib.ImageDrawPixel(dst: ref copy, posX: x, posY: y, color: recolor(color));
            }
        }

        var texture = Upload(copy);
        Raylib.UnloadImage(copy);
        return texture;
    }

    private static Texture2D Upload(Image image)
    {
        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        return texture;
    }
}
