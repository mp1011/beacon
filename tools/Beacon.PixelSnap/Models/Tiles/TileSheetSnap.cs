namespace Beacon.PixelSnap.Models.Tiles;

/// <summary>Either the snapped sheet or why its layout was not found; never both.</summary>
public sealed record TileSheetSnap(TileSheetResult? Result, string? Error);
