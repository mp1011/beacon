using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyPlayerInputTests
{
    [Fact]
    public void WalksAndJumpsFromTheSameStepsInput()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        var input = new InputState { RightHeld = true, JumpPressed = true };

        new ApplyPlayerInput(new SetPlayerHorizontalVelocity(player, input), new StartPlayerJump(player, input, new StartJump())).Execute();

        Assert.Equal(Player.MoveSpeed, player.Velocity.X);
        Assert.True(player.Velocity.Y < 0);
        Assert.False(input.JumpPressed);
    }
}
