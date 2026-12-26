namespace Beacon.Core.Models.Level;

/// <summary>What a tile is to a body: its type and, for a slanted type, its line (meaningless for any other).</summary>
public readonly record struct TileShape(TileType Type, Slant Slant = default);
