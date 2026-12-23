namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>Every frame made from the recipe, with the holes left in each.</summary>
public sealed record RebuiltAnimation(
    StabilizeRecipe Recipe,
    IReadOnlyList<RebuiltFrame> Frames,
    IReadOnlyList<IReadOnlyList<PixelPoint>> Holes);
