namespace Beacon.PixelSnap.Models.Snapping;

/// <summary>Either the report of a finished conversion or why the image could not be converted; never both.</summary>
public sealed record Conversion(string? Report, string? Error);
