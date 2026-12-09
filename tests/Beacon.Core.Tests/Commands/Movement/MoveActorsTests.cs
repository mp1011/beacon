namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    [Fact]
    public void MovesThePlayerAndTheOrc()
    {
        var player = new Player();
        var orc = new Orc { BoxLeft = 100 };
        var moveBody = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new FindTileType(TestTileMaps.Open()))));

        new MoveActors(player, orc, new DriveOrc(orc, player, new ApplyOrcKnockback(orc)), moveBody).Execute();

        Assert.Equal(ApplyGravity.Gravity, player.Velocity.Y);
        Assert.Equal(ApplyGravity.Gravity, orc.Velocity.Y);
    }
}
