namespace Beacon.Core.Models.Light;

/// <summary>
/// The precomputed light of the world's Beacons, by tile, filled by <see cref="Commands.Light.LoadLightCache"/> once it
/// has checked every Beacon's key. Empty until a world is loaded.
/// </summary>
public sealed class LightCache
{
    public IReadOnlyDictionary<TileCoordinate, LightWindow> Windows { get; set; } =
        new Dictionary<TileCoordinate, LightWindow>();
}
