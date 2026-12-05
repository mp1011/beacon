namespace Beacon.PixelSnap.Models.Snapping;

/// <summary>The files a run wrote; <see cref="GridPath"/> is null without --debug.</summary>
public sealed record SnapOutputs(string PixelsPath, string? GridPath);
