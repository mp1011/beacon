namespace Beacon.Core.Models.Level;

/// <summary>Integer address of a tile. X grows rightward, Y grows downward.</summary>
public readonly record struct TileCoordinate(int X, int Y);
