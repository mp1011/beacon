namespace Beacon.PixelSnap.Models.Tiles;

/// <summary>Adjacent source columns (or rows), <c>[Start, End)</c>, that each look like part of a separator line.</summary>
public sealed record SeparatorRun(int Start, int End);
