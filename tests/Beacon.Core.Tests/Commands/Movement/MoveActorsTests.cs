namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    [Fact]
    public void MovesThePlayerAndTheOrc()
    {
        var player = new Player();
        var orc = new Orc { BoxLeft = 100 };
        var findSolidTiles = new FindSolidTiles(new FindTileType(TestTileMaps.Open()));
        var moveBodies = new MoveBodiesWithoutOverlap(
            new MoveBody(new ApplyGravity(), new MoveWithTileCollision(findSolidTiles)),
            new SeparateBodies(findSolidTiles)
        );

        var sense = new SensePlayer(player);
        var build = new BuildOrcBehavior(
            new IdleBehavior(sense),
            new ChaseBehavior(sense),
            new MeleeAttackBehavior(sense),
            new KnockbackBehavior(),
            sensePlayer: sense
        );
        var runOrcBehavior = new RunOrcBehavior(orc, buildOrcBehavior: build, new RunBehavior());

        new MoveActors(player, orc, runOrcBehavior, moveBodies).Execute();

        Assert.Equal(expected: ApplyGravity.Gravity, actual: player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: orc.Velocity.Y);
    }
}
