namespace Beacon.PixelSnap.Models.Options;

/// <summary>Either options or an error message, never both.</summary>
public sealed record ParsedArguments(PixelSnapOptions? Options, string? Error);
