namespace Beacon.SpriteStabilizer.Models.Recipes;

/// <summary>Pixels of one frame, in that frame, that go back to how they were generated, over any part.</summary>
public sealed record KeptArea(int Frame, IReadOnlySet<PixelPoint> Mask);
