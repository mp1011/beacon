namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>The rows of the region list and the one that is selected, or -1.</summary>
public sealed record RegionList(List<RegionEntry> Entries, int Selected);
