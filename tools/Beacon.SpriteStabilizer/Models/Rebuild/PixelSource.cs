namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>Where a pixel of a rebuilt frame came from.</summary>
public enum PixelSource
{
    Generated,
    Part,
    Bridge,
    Kept,
    Fixed,
}
