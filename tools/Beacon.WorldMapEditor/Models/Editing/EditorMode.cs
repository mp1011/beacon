namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>What the mouse edits on the map.</summary>
public enum EditorMode
{
    Regions,
    SecondaryRegions,
    Tiles,
    Beacons,

    /// <summary>Shows each tile's Dark Level from the checked Beacons; the mouse only pans.</summary>
    ViewLightLevels,
}
