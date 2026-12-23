namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>Where one pixel came from, and the index of the part when it was one.</summary>
public readonly record struct PixelOwner(PixelSource Source, int Part = -1);
