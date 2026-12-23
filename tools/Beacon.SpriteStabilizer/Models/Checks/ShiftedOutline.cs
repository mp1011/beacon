namespace Beacon.SpriteStabilizer.Models.Checks;

/// <summary>Two frames whose outlines match only once one is moved: an origin or region is probably off.</summary>
/// <param name="Frame">The earlier frame.</param>
/// <param name="Other">The later frame, the one to move.</param>
/// <param name="Shift">How far to move the later frame's art, as drawn in game, to match.</param>
/// <param name="InPlace">Pixels that are opaque in only one of the two as they are.</param>
/// <param name="Shifted">Pixels that are opaque in only one of the two once moved.</param>
public sealed record ShiftedOutline(int Frame, int Other, PixelPoint Shift, int InPlace, int Shifted);
