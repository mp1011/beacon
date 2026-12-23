namespace Beacon.SpriteStabilizer.Models.Recipes;

/// <summary>A piece of the keyframe that is the same pixels in every frame, only moved.</summary>
/// <param name="Mask">Its pixels, in the keyframe.</param>
/// <param name="AttachedTo">Index of the part whose edge it stays joined to when it moves on its own, if any.</param>
/// <param name="Offsets">How far it moves from the keyframe to each frame; null leaves that frame as generated.</param>
public sealed record RecipePart(
    string Name,
    IReadOnlySet<PixelPoint> Mask,
    int? AttachedTo,
    IReadOnlyList<PixelPoint?> Offsets);
