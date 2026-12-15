namespace Beacon.Core.Tests.Commands.Movement;

public class CutPlayerJumpTests
{
    [Theory]
    [InlineData(false, -1300, -PlayerTuning.ReleasedJumpSpeed)]
    [InlineData(true, -1300, -1300)]
    [InlineData(false, -200, -200)] // already slower than the cap
    [InlineData(false, 500, 500)]   // falling
    public void AReleasedJumpKeyCapsTheRisingSpeed(bool held, int velocity, int expected)
    {
        var player = new Player { Velocity = { Y = velocity } };

        new CutPlayerJump(player, new InputState { JumpHeld = held }).Execute();

        Assert.Equal(expected, actual: player.Velocity.Y);
    }

    [Fact]
    public void AStompBounceIsNotCutShort()
    {
        var player = new Player { StompBounceDirection = 1, Velocity = { Y = -PlayerTuning.StompBounceSpeed } };

        new CutPlayerJump(player, new InputState()).Execute();

        Assert.Equal(expected: -PlayerTuning.StompBounceSpeed, actual: player.Velocity.Y);
    }
}
