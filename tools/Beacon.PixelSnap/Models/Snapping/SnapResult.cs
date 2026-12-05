namespace Beacon.PixelSnap.Models.Snapping;

/// <summary>
/// The pixel art and how it was found. <see cref="Candidates"/> are the detected grids, best first (the chosen grid
/// is first unless the caller overrode it).
/// </summary>
public sealed record SnapResult(
    RgbaImage ArtPixels,
    GridCandidate Chosen,
    IReadOnlyList<GridCandidate> Candidates,
    int PaletteSize,
    double PaletteError);
