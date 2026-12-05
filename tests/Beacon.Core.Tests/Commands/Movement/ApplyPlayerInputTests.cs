namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyPlayerInputTests
{
    [Fact]
    public void WalksAndJumpsFromTheSameStepsInput()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        var input = new InputState { RightHeld = true, JumpPressed = true };

        new ApplyPlayerInput(new SetPlayerHorizontalVelocity(player, input), new TurnPlayer(player), new StartPlayerJump(player, input, new StartJump())).Execute();

        Assert.Equal(Player.MoveSpeed, player.Velocity.X);
        Assert.True(player.Velocity.Y < 0);
        Assert.False(input.JumpPressed);
    }

    [Fact]
    public void HoldingLeftTurnsThePlayerInTheSameStep()
    {
        var player = new Player();
        var input = new InputState { LeftHeld = true };

        new ApplyPlayerInput(new SetPlayerHorizontalVelocity(player, input), new TurnPlayer(player), new StartPlayerJump(player, input, new StartJump())).Execute();

        Assert.True(player.FacingLeft);
    }
}
