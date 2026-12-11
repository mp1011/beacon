namespace Beacon.PixelSnap.Models.Tiles;

/// <summary>Either the tiles' interiors, row by row, or why the layout was not found; never both.</summary>
public sealed record TileLayout(IReadOnlyList<TileInterior>? Interiors, string? Error);
