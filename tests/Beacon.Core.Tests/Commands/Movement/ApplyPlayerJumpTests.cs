namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyPlayerJumpTests
{
    [Fact]
    public void ATappedJumpIsStartedAndCutInTheSameStep()
    {
        var player = new Player { Collision = { IsGrounded = true } };
        var input = new InputState { JumpPressed = true };

        new ApplyPlayerJump(
            new DropThroughPlatform(player, input),
            new StartPlayerJump(player, input, new LaunchJump()),
            new CutPlayerJump(player, input)
        ).Execute();

        Assert.Equal(expected: -PlayerTuning.ReleasedJumpSpeed, actual: player.Velocity.Y);
    }
}
