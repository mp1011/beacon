namespace Beacon.PixelSnap.Models.Snapping;

/// <summary>An image reduced to a palette, with the RMS color error over its opaque pixels (0..255 scale).</summary>
public sealed record QuantizedImage(RgbaImage Image, int PaletteSize, double Error);
