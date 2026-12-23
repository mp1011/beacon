namespace Beacon.SpriteStabilizer.Models.Offsets;

/// <summary>How well an area of the keyframe matches a frame when moved by an offset.</summary>
/// <param name="Score">1 for the same pixels, 0 for nothing alike.</param>
/// <param name="Identical">The share of pixels that are exactly the same.</param>
public sealed record OffsetScore(PixelPoint Offset, double Score, double Identical);
