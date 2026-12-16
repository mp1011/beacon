namespace Beacon.Core.Commands.Light;

/// <summary>
/// Replaces the light map with the light of every active Beacon; run it again when the set of active Beacons changes.
/// The one place that chooses where light comes from: the world takes each Beacon's window from the
/// <see cref="LightCache"/> and never traces, so it throws <see cref="InvalidOperationException"/> for a Beacon the cache
/// lacks; a level is traced (see <see cref="TraceBeaconLight"/>).
/// </summary>
[ExceedsDependencyLimit("Chooses between the world's cached light and tracing a level.")]
public sealed class LightActiveBeacons(
    TileMap tileMap,
    LightMap lightMap,
    WorldStreaming world,
    LightCache lightCache,
    TraceBeaconLight traceBeaconLight)
{
    public void Execute()
    {
        if (!ReferenceEquals(objA: tileMap.Regions, objB: world.Loaded))
        {
            traceBeaconLight.Execute();
            return;
        }

        lightMap.Windows = tileMap.Beacons.Where(beacon => beacon.Active).Select(Cached).ToList();
    }

    private LightWindow Cached(LevelBeacon beacon)
    {
        var tile = beacon.Tile;
        return lightCache.Windows.TryGetValue(key: tile, value: out var window)
            ? window
            : throw new InvalidOperationException($"No light is cached for the Beacon at {tile.X},{tile.Y}.");
    }
}
