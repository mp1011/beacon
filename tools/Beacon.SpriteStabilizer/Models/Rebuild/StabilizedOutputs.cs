namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>The pictures <c>apply</c> drew, and how many pixels two overlapping regions disagreed on.</summary>
public sealed record StabilizedOutputs(string Still, string Moving, int Conflicts);
