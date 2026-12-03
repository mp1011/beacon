using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Tests.Commands.Movement;

public class StartJumpTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaunchesOnlyAGroundedBody(bool grounded)
    {
        var npc = new DummyTestNPC { Collision = { IsGrounded = grounded } };

        new StartJump().Execute(npc);

        Assert.Equal(grounded, npc.Velocity.Y < 0);
    }
}
