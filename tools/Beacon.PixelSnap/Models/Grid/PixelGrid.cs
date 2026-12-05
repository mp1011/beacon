namespace Beacon.PixelSnap.Models.Grid;

/// <summary>
/// Where the art pixels sit in a source image, in source pixels. Art pixels are square, <see cref="PixelSize"/> wide;
/// art pixel column <c>i</c> spans <c>[OffsetX + i * PixelSize, OffsetX + (i + 1) * PixelSize)</c>, likewise rows.
/// Offsets lie in <c>[0, PixelSize)</c>.
/// </summary>
public sealed record PixelGrid(double PixelSize, double OffsetX, double OffsetY);
