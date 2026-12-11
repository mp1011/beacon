namespace Beacon.Core.Tests.Commands.Movement;

public class MoveBodiesWithoutOverlapTests
{
    [Fact]
    public void MovesBothBodiesAndKeepsThemApart()
    {
        var findSolidTiles = new FindSolidTiles(new FindTileType(TestTileMaps.Open()));
        var move = new MoveBodiesWithoutOverlap(
            new MoveBody(new ApplyGravity(), new MoveWithTileCollision(findSolidTiles)),
            new SeparateBodies(findSolidTiles)
        );
        var player = new Player { };
        var orc = new Orc { BoxLeft = player.BoxRight };
        orc.BoxTop = player.BoxBottom - orc.Height;
        player.Velocity.X = 383;
        var orcLeft = orc.BoxLeft;

        move.Execute(first: player, second: orc);

        Assert.Equal(expected: ApplyGravity.Gravity, actual: player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: orc.Velocity.Y);
        Assert.True(orc.BoxLeft > orcLeft);
        Assert.True(player.BoxRight <= orc.BoxLeft);
    }
}
