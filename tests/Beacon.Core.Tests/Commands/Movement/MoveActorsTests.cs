namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    [Fact]
    public void MovesThePlayerAndTheNpc()
    {
        var player = new Player();
        var npc = new DummyTestNPC { Position = { X = 100 } };
        var moveBody = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new FindTileType(TestTileMaps.Open()))));

        new MoveActors(player, npc, moveBody).Execute();

        Assert.Equal(ApplyGravity.Gravity, player.Velocity.Y);
        Assert.Equal(ApplyGravity.Gravity, npc.Velocity.Y);
    }
}
