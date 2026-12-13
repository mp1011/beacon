namespace Beacon.Core.Models.Hud;

/// <summary>
/// One image piece of the HUD: <see cref="Source"/> (in sheet pixels, possibly cut short) drawn 1:1 with its top left at
/// <see cref="Position"/> in HUD pixels. A heart holding only part of its hitpoints has some
/// <see cref="MissingHitpoints"/>, which fades its red.
/// </summary>
public readonly record struct HudPiece(string Region, PixelRect Source, PixelPoint Position, bool FlippedVertically = false)
{
    public int MissingHitpoints { get; init; }
}
