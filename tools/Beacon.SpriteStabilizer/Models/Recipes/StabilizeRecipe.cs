namespace Beacon.SpriteStabilizer.Models.Recipes;

/// <summary>
/// How to rebuild one animation. Parts are painted in order, and their masks do not overlap: a pixel named by several
/// belongs to the last. Whatever no part covers stays as generated.
/// </summary>
/// <param name="Keyframe">Index of the frame the parts are copied from.</param>
public sealed record StabilizeRecipe(
    int Keyframe,
    IReadOnlyList<RecipePart> Parts,
    IReadOnlyList<KeptArea> Kept,
    IReadOnlyList<PixelFix> Fixes);
