namespace Beacon.Core.Commands.Light;

/// <summary>
/// The current light of the given Beacons against every region of the world, loaded or not, each keyed (see
/// <see cref="ComputeBeaconLightKey"/>) and in the order given. A Beacon whose tile and key an earlier cache holds keeps
/// that window; the others are traced (see <see cref="PlanLightBake"/>). The world must have been parsed.
/// </summary>
[ExceedsDependencyLimit("Keys each Beacon's window, asks what still holds and traces the rest.")]
public sealed class BakeLightCache(
    WorldStreaming world,
    BuildSolidWindow buildSolidWindow,
    ComputeBeaconLightKey computeKey,
    TraceLightWindow traceLightWindow,
    SpreadLightWindow spreadLightWindow,
    PlanLightBake planLightBake)
{
    public (List<CachedBeaconLight> Beacons, int Reused, int Traced, int Dropped) Execute(
        IReadOnlyList<TileCoordinate> beacons,
        IReadOnlyList<CachedBeaconLight> previous
    )
    {
        var solid = beacons.ToDictionary(keySelector: beacon => beacon, elementSelector: Solid);
        var current = beacons.Select(beacon => (Tile: beacon, Key: Key(beacon: beacon, solid[beacon]))).ToList();
        var (reused, trace, dropped) = planLightBake.Execute(previous, current);

        var lights = reused.ToDictionary(keySelector: light => light.Tile);
        foreach (var (tile, key) in current.Where(beacon => trace.Contains(beacon.Tile)))
        {
            var window = spreadLightWindow.Execute(traceLightWindow.Execute(beacon: tile, solid[tile]), solid[tile]);
            lights[tile] = new CachedBeaconLight(tile, key, window);
        }

        return (beacons.Select(beacon => lights[beacon]).ToList(), reused.Count, trace.Count, dropped);
    }

    private bool[] Solid(TileCoordinate beacon) => buildSolidWindow.Execute(
        world.Regions,
        origin: LightWindow.OriginAround(beacon),
        size: LightWindow.BeaconSize
    );

    private byte[] Key(TileCoordinate beacon, bool[] solid) =>
        computeKey.Execute(beacon, lightVersion: ComputeBeaconLightKey.LightVersion, solid);
}
