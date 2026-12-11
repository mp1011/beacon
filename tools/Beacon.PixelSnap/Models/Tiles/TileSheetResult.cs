namespace Beacon.PixelSnap.Models.Tiles;

/// <summary>The assembled sheet and the interiors its tiles were read from.</summary>
public sealed record TileSheetResult(
    RgbaImage ArtPixels,
    IReadOnlyList<TileInterior> Interiors,
    int PaletteSize,
    double PaletteError);
