namespace Beacon.Core.Tests;

/// <summary>Builds the real step of every enemy's behavior for tests, over an untraced light map (every empty tile is unlit).</summary>
internal static class TestEnemyBehaviors
{
    public static RunEnemyBehavior Run(EnemyRoster roster, TileMap? map = null, StaminaBands? bands = null)
    {
        map ??= TestTileMaps.Open();
        var regulate = new RegulateEnemyStamina(new FindStaminaLimit(
            staminaBands: bands ?? new StaminaBands(),
            new MeasureLightDistance(tileMap: map, lightMap: new LightMap(), findTileType: map.TypeFinder())
        ));
        return new RunEnemyBehavior(roster, new RunBehavior(), regulateEnemyStamina: regulate);
    }
}
