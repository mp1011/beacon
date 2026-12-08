namespace Beacon.Web.Models.Rendering;

/// <summary>The sprite sheet images, loaded into GPU textures once the window is open.</summary>
public sealed class SpriteTextures
{
    /// <summary>By the image name each <c>SpriteSheet</c> carries.</summary>
    public Dictionary<string, Texture2D> ByImage { get; } = [];
}
