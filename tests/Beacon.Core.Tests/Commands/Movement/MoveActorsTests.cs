namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    [Fact]
    public void MovesThePlayerAndTheOrc()
    {
        var player = new Player();
        var orc = new Orc { BoxLeft = 100 };
        var map = TestTileMaps.Open();
        var findSolidTiles = new FindSolidTiles(map.TypeFinder());
        var moveBodies = new MoveBodiesWithoutOverlap(
            new MoveBody(new ApplyGravity(), new MoveWithTileCollision(findSolidTiles)),
            new SeparateBodies(findSolidTiles)
        );

        var runOrcBehavior = TestOrcBehaviors.Build(orc, player, map);

        new MoveActors(player, orc, runOrcBehavior, moveBodies, new StompEnemy(player, orc)).Execute();

        Assert.Equal(expected: ApplyGravity.Gravity, actual: player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: orc.Velocity.Y);
    }
}
