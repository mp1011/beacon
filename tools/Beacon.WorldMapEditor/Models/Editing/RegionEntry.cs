namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>One row of the region list: which kind of region it is, its index in that kind's list and its label.</summary>
public sealed record RegionEntry(bool Secondary, int Index, string Label);
