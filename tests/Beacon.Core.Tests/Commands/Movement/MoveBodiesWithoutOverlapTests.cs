namespace Beacon.Core.Tests.Commands.Movement;

public class MoveBodiesWithoutOverlapTests
{
    [Fact]
    public void MovesBothBodiesAndKeepsThemApart()
    {
        var map = TestTileMaps.Open();
        var move = new MoveBodiesWithoutOverlap(
            new MoveBody(new ApplyGravity(), moveWithTileCollision: map.Collider()),
            separateBodies: map.Separator()
        );
        var player = new Player { };
        var orc = new Orc { BoxLeft = player.BoxRight };
        orc.BoxTop = player.BoxBottom - orc.Height;
        player.Velocity.X = 383;
        var orcLeft = orc.BoxLeft;

        move.Execute(first: player, others: [orc]);

        Assert.Equal(expected: ApplyGravity.Gravity, actual: player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: orc.Velocity.Y);
        Assert.True(orc.BoxLeft > orcLeft);
        Assert.True(player.BoxRight <= orc.BoxLeft);
    }

    [Fact]
    public void ADeadOrcDoesNotStopThePlayer()
    {
        var map = TestTileMaps.Open();
        var move = new MoveBodiesWithoutOverlap(
            new MoveBody(new ApplyGravity(), moveWithTileCollision: map.Collider()),
            separateBodies: map.Separator()
        );
        var player = new Player();
        var orc = new Orc { BoxLeft = player.BoxRight, Health = 0 };
        orc.BoxTop = player.BoxBottom - orc.Height;
        player.Velocity.X = 383;
        var orcLeft = orc.BoxLeft;

        move.Execute(first: player, others: [orc]);

        Assert.Equal(expected: orcLeft, actual: orc.BoxLeft);
        Assert.True(player.BoxRight > orc.BoxLeft);
    }
}
