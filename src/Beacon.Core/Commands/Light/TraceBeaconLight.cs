namespace Beacon.Core.Commands.Light;

/// <summary>
/// Replaces the light map with the light of every active Beacon, traced over the tile map's regions, each Beacon into
/// its own window (see <see cref="TraceLightWindow"/>). This lights a level; the world takes its light from the cache
/// instead (see <see cref="LightActiveBeacons"/>).
/// </summary>
public sealed class TraceBeaconLight(
    TileMap tileMap,
    LightMap lightMap,
    BuildSolidWindow buildSolidWindow,
    TraceLightWindow traceLightWindow)
{
    public void Execute() =>
        lightMap.Windows = tileMap.Beacons.Where(beacon => beacon.Active).Select(Trace).ToList();

    private LightWindow Trace(LevelBeacon beacon)
    {
        var solid = buildSolidWindow.Execute(
            tileMap.Regions,
            origin: LightWindow.OriginAround(beacon.Tile),
            size: LightWindow.BeaconSize
        );
        return traceLightWindow.Execute(beacon.Tile, solid);
    }
}
