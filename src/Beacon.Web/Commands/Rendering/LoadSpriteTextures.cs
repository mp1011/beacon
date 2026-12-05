namespace Beacon.Web.Commands.Rendering;

/// <summary>Loads the embedded sprite sheet images into point-filtered textures. Needs the window to be open.</summary>
public sealed class LoadSpriteTextures(OpenEmbeddedResource openEmbeddedResource, SpriteTextures textures)
{
    public void Execute() => textures.Hero = Load("hero.pixels.png");

    private Texture2D Load(string name)
    {
        using var stream = openEmbeddedResource.Execute(name);
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);

        // The browser build has no file system holding our content, so the image is decoded from memory.
        var image = Raylib.LoadImageFromMemory(Path.GetExtension(name), bytes.ToArray());
        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        return texture;
    }
}
