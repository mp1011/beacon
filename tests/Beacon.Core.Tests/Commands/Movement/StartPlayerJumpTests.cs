using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Tests.Commands.Movement;

public class StartPlayerJumpTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void JumpsOnlyWhenPressedWhileGroundedAndAlwaysConsumesThePress(bool pressed, bool grounded, bool jumps)
    {
        var player = new Player { Collision = { IsGrounded = grounded } };
        var input = new InputState { JumpPressed = pressed };

        new StartPlayerJump(player, input, new StartJump()).Execute();

        Assert.Equal(jumps, player.Velocity.Y < 0);
        Assert.False(input.JumpPressed);
    }
}
