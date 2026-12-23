namespace Beacon.SpriteStabilizer.Models.Sheets;

/// <summary>One animation with the images it is in.</summary>
/// <param name="Sheet">The sheet as it is now.</param>
/// <param name="Original">The untouched copy, or <paramref name="Sheet"/> when there is none yet.</param>
/// <param name="Generated">The frames cut from <paramref name="Original"/>.</param>
/// <param name="Current">The frames cut from <paramref name="Sheet"/>.</param>
public sealed record LoadedAnimation(
    SheetFiles Files,
    AnimationFrames Animation,
    RgbaImage Sheet,
    RgbaImage Original,
    IReadOnlyList<RgbaImage> Generated,
    IReadOnlyList<RgbaImage> Current);
