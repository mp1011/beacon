namespace Beacon.SpriteStabilizer.Models.Recipes;

/// <summary>One recolored pixel. On the keyframe it is made before the parts are copied, so it reaches every frame.</summary>
public sealed record PixelFix(int Frame, PixelPoint At, Rgba Color);
