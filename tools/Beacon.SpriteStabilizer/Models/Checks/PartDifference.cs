namespace Beacon.SpriteStabilizer.Models.Checks;

/// <summary>One part in one frame, compared with the keyframe after undoing its offset.</summary>
/// <param name="Compared">Pixels of the part that show in the frame, so were compared.</param>
/// <param name="Skipped">Pixels that are covered, kept, fixed or outside the frame, so were not.</param>
/// <param name="Different">The pixels that differ, in the frame.</param>
public sealed record PartDifference(int Part, int Frame, int Compared, int Skipped, IReadOnlyList<PixelPoint> Different);
