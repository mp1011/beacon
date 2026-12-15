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

        Assert.Equal(expected: (direction * PlayerTuning.MoveSpeed, 7), actual: (player.Velocity.X, player.Velocity.Y));
        Assert.Equal(expected: (direction * DummyTestNPC.MoveSpeed, 7), actual: (npc.Velocity.X, npc.Velocity.Y));
    }
}
