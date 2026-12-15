namespace Beacon.Core.Tests;

/// <summary>Builds the JawBat's real behavior step for tests.</summary>
internal static class TestJawBatBehaviors
{
    /// <summary>A player too far away for any JawBat in a test to notice.</summary>
    public static Player FarAwayPlayer()
    {
        var player = new Player();
        player.Position.X = 100 * JawBatTuning.AggroRangeX;
        return player;
    }

    public static RunJawBatBehavior Build(JawBat jawBat, Player? player = null, TileMap? map = null)
    {
        player ??= FarAwayPlayer();
        var sense = new SensePlayer(player);
        var tiles = (map ?? TestTileMaps.Open()).TypeFinder();
        var build = new BuildJawBatBehavior(
            new HoverBehavior(),
            new FlyingChaseBehavior(sensePlayer: sense, new TargetBesidePlayer(player)),
            new JawBatBiteBehavior(sense),
            new BumpBehavior(),
            new RecoverBehavior(new FindGroundBelow(tiles)),
            new DeathBehavior(),
            sensePlayer: sense,
            new CanJawBatBite(player, new CheckLineOfSight(tiles)),
            new IsJawBatBiteOver(player)
        );
        return new RunJawBatBehavior(jawBat, buildJawBatBehavior: build, new RunBehavior(), new FlapJawBat());
    }
}
