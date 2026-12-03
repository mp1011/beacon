using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Tests.Interfaces.Spatial;

public class WalkerExtensionsTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    public void EachWalkerWalksAtItsOwnSpeed(int direction)
    {
        var player = new Player { Velocity = { Y = 7 } };
        var npc = new DummyTestNPC { Velocity = { Y = 7 } };

        player.Walk(direction);
        npc.Walk(direction);

        Assert.Equal((direction * Player.MoveSpeed, 7), (player.Velocity.X, player.Velocity.Y));
        Assert.Equal((direction * DummyTestNPC.MoveSpeed, 7), (npc.Velocity.X, npc.Velocity.Y));
    }
}
