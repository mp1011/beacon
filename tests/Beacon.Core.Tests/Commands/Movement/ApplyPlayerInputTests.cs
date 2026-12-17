namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyPlayerInputTests
{
    [Fact]
    public void WalksAndJumpsFromTheSameStepsInput()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        var input = new InputState { RightHeld = true, JumpPressed = true, JumpHeld = true };

        Apply(player, input);

        Assert.Equal(expected: PlayerTuning.Acceleration, actual: player.Velocity.X);
        Assert.True(player.Velocity.Y < 0);
        Assert.False(input.JumpPressed);
    }

    [Fact]
    public void HoldingLeftTurnsThePlayerInTheSameStep()
    {
        var player = new Player();
        var input = new InputState { LeftHeld = true };

        Apply(player, input);

        Assert.True(player.FacingLeft);
    }

    [Fact]
    public void ACrouchingPlayerTurnsButNeitherWalksNorJumps()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        player.Velocity.X = PlayerTuning.MoveSpeed;
        var input = new InputState { DownHeld = true, LeftHeld = true, JumpPressed = true, JumpHeld = true };

        Apply(player, input);

        Assert.True(player.IsCrouching);
        Assert.True(player.FacingLeft);
        Assert.Equal(expected: (0, 0, false), actual: (player.Velocity.X, player.Velocity.Y, input.JumpPressed));
    }

    private static void Apply(Player player, InputState input) => new ApplyPlayerInput(
        new SetPlayerCrouch(player, input),
        new SetPlayerHorizontalVelocity(player, input),
        new TurnPlayer(player, input),
        new ApplyPlayerJump(
            new DropThroughPlatform(player, input),
            new StartPlayerJump(player, input, new LaunchJump()),
            new CutPlayerJump(player, input)
        )
    ).Execute();
}
