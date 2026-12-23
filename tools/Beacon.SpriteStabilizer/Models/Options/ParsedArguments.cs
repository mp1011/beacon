namespace Beacon.SpriteStabilizer.Models.Options;

/// <summary>The options, or why there are none. Neither means help was asked for.</summary>
public sealed record ParsedArguments(StabilizerOptions? Options, string? Error);
