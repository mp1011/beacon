namespace Beacon.SpriteStabilizer.Models.Sheets;

/// <summary>The files that belong to one sprite sheet image.</summary>
/// <param name="Image">The sheet the game draws, which <c>apply</c> rewrites.</param>
/// <param name="Json">The regions, hitboxes and origins; never written.</param>
/// <param name="Original">The untouched copy <c>apply</c> starts from; made by the first <c>apply</c>.</param>
/// <param name="Recipe">What <c>apply</c> does to each animation.</param>
public sealed record SheetFiles(string Image, string Json, string Original, string Recipe)
{
    /// <summary>The image holding the frames as generated: the untouched copy once there is one.</summary>
    public string Generated => File.Exists(Original) ? Original : Image;
}
