namespace Beacon.PixelSnap.Models.Grid;

/// <summary>
/// A block of <see cref="Columns"/> by <see cref="Rows"/> art pixels, its top-left corner at (<see cref="Left"/>,
/// <see cref="Top"/>) in the source. Unlike <see cref="PixelGrid"/>, an art pixel may be wider than it is tall.
/// </summary>
public sealed record CellGrid(double Left, double Top, double CellWidth, double CellHeight, int Columns, int Rows);
