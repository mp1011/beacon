namespace Beacon.Core.Models.Level;

/// <summary>The floor under one pixel column: the tile it belongs to, that tile's shape and the floor's world pixel Y.</summary>
public readonly record struct FloorSurface(TileCoordinate Tile, TileShape Shape, int Y);
