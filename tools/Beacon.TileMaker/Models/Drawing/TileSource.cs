namespace Beacon.TileMaker.Models.Drawing;

/// <summary>The cells of a sheet that a tile was opened from.</summary>
public sealed record TileSource(TilesetSheet Sheet, Rectangle Cells);
