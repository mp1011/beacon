namespace Beacon.Core.Models.Spatial;

/// <summary>An immutable axis-aligned rectangle in whole pixels; X and Y are its top-left corner.</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height);
