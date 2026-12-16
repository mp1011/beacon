namespace Beacon.Core.Tests;

/// <summary>Builds the orc's real state machine for tests, and the step that runs it.</summary>
internal static class TestOrcBehaviors
{
    public static BuildOrcBehavior Graph(Player player, KnockbackSettings? knockback = null)
    {
        var sense = new SensePlayer(player);
        return new BuildOrcBehavior(
            new IdleBehavior(sense),
            new ChaseBehavior(sense),
            new MeleeAttackBehavior(sense),
            new KnockbackBehavior(knockback ?? new KnockbackSettings { Speed = 300, Steps = 6 }),
            new DeathBehavior(),
            sensePlayer: sense
        );
    }

    /// <summary>Gives the orc the machine, and returns the step of a roster holding only it.</summary>
    public static RunEnemyBehavior Build(Orc orc, Player player, TileMap map, DarkLevelBands? bands = null, KnockbackSettings? knockback = null)
    {
        orc.InitialState = Graph(player, knockback).Execute();
        return TestEnemyBehaviors.Run(TestRosters.Of(orc), map, bands);
    }
}
