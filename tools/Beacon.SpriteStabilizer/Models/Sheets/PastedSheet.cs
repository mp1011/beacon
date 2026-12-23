namespace Beacon.SpriteStabilizer.Models.Sheets;

/// <summary>A sheet with frames put back.</summary>
/// <param name="Conflicts">Pixels two overlapping frames wanted in different colors; the later frame won.</param>
public sealed record PastedSheet(RgbaImage Image, int Conflicts);
