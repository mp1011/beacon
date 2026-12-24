namespace Beacon.Core.Models.Level;

/// <summary>
/// A rectangle of a sheet's cells that repeats as one pattern in auto tiling, by its upper left cell (counted from 0) and its
/// size in cells.
/// </summary>
public sealed record AutoTileRegion(int Column, int Row, int TilesX, int TilesY);
