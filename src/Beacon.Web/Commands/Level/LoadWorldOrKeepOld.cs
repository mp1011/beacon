namespace Beacon.Web.Commands.Level;

/// <summary>
/// Replaces the loaded world with another (see <see cref="LoadWorld"/>), restoring the progress to keep (see
/// <see cref="KeptProgress"/>). When that throws, at whatever stage, it puts the
/// old world's map back and throws on, so play goes on where it was. Call only while the world is loaded.
/// </summary>
[ExceedsDependencyLimit("What it puts back after a failure, and what it keeps over a success, live in separate models.")]
public sealed class LoadWorldOrKeepOld(
    LoadWorld loadWorld,
    TileMap tileMap,
    WorldStreaming world,
    PlaceTileRegions placeTileRegions)
{
    public void Execute(IReadOnlyDictionary<string, byte[]> files, KeptProgress keep)
    {
        var (loaded, layers, spawn) = (tileMap.Regions, tileMap.Layers, tileMap.Spawn);
        var (beacons, enemies, all) = (tileMap.Beacons, tileMap.EnemySpawns, world.Regions);
        try
        {
            loadWorld.Execute(files, keep);
        }
        catch
        {
            // The light cache is not restored: loading replaces it only once everything else has succeeded.
            placeTileRegions.Execute(loaded);
            (world.Regions, world.Loaded) = (all, tileMap.Regions);
            (tileMap.Layers, tileMap.Spawn) = (layers, spawn);
            (tileMap.Beacons, tileMap.EnemySpawns) = (beacons, enemies);
            throw;
        }
    }
}
