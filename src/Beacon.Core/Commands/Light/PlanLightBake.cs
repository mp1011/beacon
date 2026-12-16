namespace Beacon.Core.Commands.Light;

/// <summary>
/// Decides what of an earlier light cache still holds: a Beacon on the same tile with the same key is reused, any other
/// current Beacon is to be traced, and an earlier Beacon whose tile holds none now is dropped.
/// </summary>
public sealed class PlanLightBake
{
    public (List<CachedBeaconLight> Reused, List<TileCoordinate> Trace, int Dropped) Execute(
        IReadOnlyList<CachedBeaconLight> previous,
        IReadOnlyList<(TileCoordinate Tile, byte[] Key)> current
    )
    {
        // Of two entries for one tile, which only a damaged file holds, the last counts.
        var earlier = new Dictionary<TileCoordinate, CachedBeaconLight>();
        foreach (var beacon in previous)
        {
            earlier[beacon.Tile] = beacon;
        }

        var reused = new List<CachedBeaconLight>();
        var trace = new List<TileCoordinate>();
        foreach (var (tile, key) in current)
        {
            if (earlier.TryGetValue(key: tile, value: out var light) && light.Key.AsSpan().SequenceEqual(key))
            {
                reused.Add(light);
            }
            else
            {
                trace.Add(tile);
            }
        }

        var dropped = earlier.Keys.Except(current.Select(beacon => beacon.Tile)).Count();
        return (reused, trace, dropped);
    }
}
