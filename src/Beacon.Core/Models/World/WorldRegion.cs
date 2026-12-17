namespace Beacon.Core.Models.World;

/// <summary>
/// A named rectangle of the world, in tiles. A region of the Main Layer has no <see cref="Layer"/>; a Secondary Region
/// does.
/// </summary>
public sealed record WorldRegion(string Name, Rectangle Bounds, SecondaryLayer? Layer = null);
