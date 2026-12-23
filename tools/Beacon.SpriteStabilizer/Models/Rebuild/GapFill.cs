namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>
/// The pixels a part uncovers by moving away from the part it is attached to, as keyframe pixels: those to fill with the
/// part's own edge, and those to leave empty.
/// </summary>
public sealed record GapFill(IReadOnlyList<PixelPoint> Bridged, IReadOnlyList<PixelPoint> Emptied);
