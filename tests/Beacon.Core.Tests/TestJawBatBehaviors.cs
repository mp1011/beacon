namespace Beacon.Core.Tests;

/// <summary>Builds the JawBat's real state machine for tests, and the step that runs it.</summary>
internal static class TestJawBatBehaviors
{
    /// <summary>A player too far away for any JawBat in a test to notice.</summary>
    public static Player FarAwayPlayer()
    {
        var player = new Player();
        player.Position.X = 100 * JawBatTuning.AggroRangeX;
        return player;
    }

    public static BuildJawBatBehavior Graph(Player player, TileMap map)
    {
        var sense = new SensePlayer(player);
        var tiles = map.TypeFinder();
        var flap = new FlapWings();
        return new BuildJawBatBehavior(
            new HoverBehavior(flap),
            new FlyingChaseBehavior(sensePlayer: sense, new TargetBesidePlayer(player), flapWings: flap),
            new JawBatBiteBehavior(sensePlayer: sense, player),
            new BumpBehavior(),
            new RecoverBehavior(new FindGroundBelow(map.ShapeFinder()), flapWings: flap),
            new RestBehavior(),
            new DeathBehavior(),
            sensePlayer: sense,
            new CanJawBatBite(player, new CheckLineOfSight(tiles)),
            new IsJawBatBiteOver(player)
        );
    }

    /// <summary>Gives the JawBat the machine, and returns the step of a roster holding only it.</summary>
    public static RunEnemyBehavior Build(
        JawBat jawBat,
        Player? player = null,
        TileMap? map = null,
        DarkLevelBands? bands = null
    )
    {
        map ??= TestTileMaps.Open();
        jawBat.InitialState = Graph(player: player ?? FarAwayPlayer(), map).Execute();
        return TestEnemyBehaviors.Run(TestRosters.OfJawBats(jawBat), map, bands);
    }
}
