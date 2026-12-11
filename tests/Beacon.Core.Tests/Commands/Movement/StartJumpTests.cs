namespace Beacon.Core.Tests.Commands.Movement;

public class StartJumpTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaunchesOnlyAGroundedBody(bool grounded)
    {
        var npc = new DummyTestNPC { Collision = { IsGrounded = grounded } };

        new StartJump(new LaunchJump()).Execute(npc);

        Assert.Equal(expected: grounded, actual: npc.Velocity.Y < 0);
    }
}
