namespace Beacon.Core.Tests;

/// <summary>Builds the real step of every enemy's behavior for tests, by default over an untraced light map (every empty tile is unlit).</summary>
internal static class TestEnemyBehaviors
{
    public static RunEnemyBehavior Run(EnemyRoster roster, TileMap? map = null, DarkLevelBands? bands = null, LightMap? light = null)
    {
        map ??= TestTileMaps.Open();
        var tiles = map.TypeFinder();
        var distance = new MeasureLightDistance(lightMap: light ?? new LightMap());
        var levels = bands ?? new DarkLevelBands();
        var findLevel = new FindDarkLevel(darkLevelBands: levels, measureLightDistance: distance);
        var findBand = new FindEnemyDarkBand(findLevel);
        return new RunEnemyBehavior(
            roster,
            new RunBehavior(),
            new ApplyDarkLevelToEnemy(
                new KillEnemyNearBeacon(darkLevelBands: levels, measureLightDistance: distance),
                new ScaleEnemyToDarkBand(findLevel),
                new RegulateEnemyStamina(findBand)
            ),
            new RepelEnemyFromBeacon(darkLevelBands: levels, measureLightDistance: distance, findTileType: tiles)
        );
    }
}
