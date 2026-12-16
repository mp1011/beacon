namespace Beacon.WorldMapEditor.Models.Regions;

/// <summary>
/// The rectangle a drag asks for, when it is not a region: one not yet named, or one refused (not <see cref="Valid"/>).
/// </summary>
public sealed record RegionGhost(Rectangle Bounds, bool Valid);
