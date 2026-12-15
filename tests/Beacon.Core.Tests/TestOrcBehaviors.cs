namespace Beacon.Core.Tests;

/// <summary>Builds the orc's real behavior step for tests, over an untraced light map (every empty tile is unlit).</summary>
internal static class TestOrcBehaviors
{
    public static RunOrcBehavior Build(Orc orc, Player player, TileMap map, StaminaBands? bands = null, KnockbackSettings? knockback = null)
    {
        var sense = new SensePlayer(player);
        var build = new BuildOrcBehavior(
            new IdleBehavior(sense),
            new ChaseBehavior(sense),
            new MeleeAttackBehavior(sense),
            new KnockbackBehavior(knockback ?? new KnockbackSettings { Speed = 300, Steps = 6 }),
            new DeathBehavior(),
            sensePlayer: sense
        );
        var regulate = new RegulateEnemyStamina(new FindStaminaLimit(
            staminaBands: bands ?? new StaminaBands(),
            new MeasureLightDistance(tileMap: map, lightMap: new LightMap(), findTileType: map.TypeFinder())
        ));
        return new RunOrcBehavior(orc, buildOrcBehavior: build, new RunBehavior(), regulateEnemyStamina: regulate);
    }
}
