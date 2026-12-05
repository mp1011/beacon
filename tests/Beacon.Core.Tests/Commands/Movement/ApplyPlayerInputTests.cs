namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyPlayerInputTests
{
    [Fact]
    public void WalksAndJumpsFromTheSameStepsInput()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        var input = new InputState { RightHeld = true, JumpPressed = true, JumpHeld = true };

        new ApplyPlayerInput(new SetPlayerHorizontalVelocity(player, input), new TurnPlayer(player, input), new StartPlayerJump(player, input, new LaunchJump()), new CutPlayerJump(player, input)).Execute();

        Assert.Equal(Player.Acceleration, player.Velocity.X);
        Assert.True(player.Velocity.Y < 0);
        Assert.False(input.JumpPressed);
    }

    [Fact]
    public void HoldingLeftTurnsThePlayerInTheSameStep()
    {
        var player = new Player();
        var input = new InputState { LeftHeld = true };

        new ApplyPlayerInput(new SetPlayerHorizontalVelocity(player, input), new TurnPlayer(player, input), new StartPlayerJump(player, input, new LaunchJump()), new CutPlayerJump(player, input)).Execute();

        Assert.True(player.FacingLeft);
    }
}
