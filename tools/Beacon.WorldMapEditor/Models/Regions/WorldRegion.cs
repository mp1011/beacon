namespace Beacon.WorldMapEditor.Models.Regions;

/// <summary>A named rectangle of the world, in tiles.</summary>
public sealed record WorldRegion(string Name, Rectangle Bounds);
