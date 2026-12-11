namespace Beacon.PixelSnap.Models.Tiles;

/// <summary>Where one tile's art sits in the source, in source pixels, inside any separator lines.</summary>
public sealed record TileInterior(int Column, int Row, double Left, double Top, double Width, double Height);
