namespace Beacon.RegionEditor.Models.Editing;

/// <summary>A named rectangle of the sheet, in image pixels.</summary>
public sealed record NamedRegion(string Name, PixelRect Rect);
