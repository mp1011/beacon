using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    [Fact]
    public void MovesThePlayerAndTheNpc()
    {
        var player = new Player();
        var npc = new DummyTestNPC { X = 100 };
        var moveBody = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new TileMap())));

        new MoveActors(player, npc, moveBody).Execute();

        Assert.Equal(ApplyGravity.Gravity, player.VelocityY);
        Assert.Equal(ApplyGravity.Gravity, npc.VelocityY);
    }
}
