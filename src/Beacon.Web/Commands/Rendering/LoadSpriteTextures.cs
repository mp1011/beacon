namespace Beacon.Web.Commands.Rendering;

/// <summary>Loads the embedded sprite and tile sheet images into point-filtered textures. Needs the window to be open and the sheets read.</summary>
[ExceedsDependencyLimit("Loads actor sprites and the tile sheet images.")]
public sealed class LoadSpriteTextures(OpenEmbeddedResource openEmbeddedResource, SpriteTextures textures, ActorSprite sprite, Orc orc, TileMap tileMap)
{
    public void Execute()
    {
        foreach (var sheet in sprite.Sheets.Concat(orc.Sprite.Sheets))
        {
            textures.ByImage[sheet.Image] = Load(sheet.Image);
        }

        foreach (var sheet in tileMap.Sheets.Values)
        {
            textures.ByImage[sheet.Image] = Load(sheet.Image);
        }
    }

    private Texture2D Load(string name)
    {
        using var stream = openEmbeddedResource.Execute(name);
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);

        // The browser build has no file system holding our content, so the image is decoded from memory.
        var image = Raylib.LoadImageFromMemory(fileType: Path.GetExtension(name), fileData: bytes.ToArray());
        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        return texture;
    }
}
