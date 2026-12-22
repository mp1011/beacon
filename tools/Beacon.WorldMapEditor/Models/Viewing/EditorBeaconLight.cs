namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>
/// The light of each Beacon View Light Levels mode has traced, by tile, kept so that a Beacon is traced again only when
/// the tiles around it change.
/// </summary>
public sealed class EditorBeaconLight
{
    public Dictionary<TileCoordinate, TracedBeaconLight> Traced { get; } = [];
}
