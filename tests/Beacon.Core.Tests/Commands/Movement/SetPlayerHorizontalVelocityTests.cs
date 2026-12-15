namespace Beacon.Core.Tests.Commands.Movement;

public class SetPlayerHorizontalVelocityTests
{
    private static int VelocityAfterOneStep(int velocity, bool left, bool right)
    {
        var player = new Player { Velocity = { X = velocity, Y = 7 } };

        new SetPlayerHorizontalVelocity(player, new InputState { LeftHeld = left, RightHeld = right }).Execute();

        Assert.Equal(expected: 7, actual: player.Velocity.Y);
        return player.Velocity.X;
    }

    [Theory]
    [InlineData(-1, false, true, -PlayerTuning.MoveSpeed)]
    [InlineData(1, true, false, PlayerTuning.MoveSpeed)]
    [InlineData(1, false, false, PlayerTuning.MoveSpeed)]
    public void AStompBounceCarriesThePlayerWhateverIsHeld(int bounce, bool left, bool right, int expected)
    {
        var player = new Player { StompBounceDirection = bounce };

        new SetPlayerHorizontalVelocity(player, new InputState { LeftHeld = left, RightHeld = right }).Execute();

        Assert.Equal(expected, actual: player.Velocity.X);
    }

    [Fact]
    public void LandingEndsAStompBounce()
    {
        var player = new Player { StompBounceDirection = 1, Collision = { IsGrounded = true } };

        new SetPlayerHorizontalVelocity(player, new InputState()).Execute();

        Assert.Equal(expected: 0, actual: player.StompBounceDirection);
        Assert.Equal(expected: 0, actual: player.Velocity.X);
    }

    [Theory]
    [InlineData(0, false, true, PlayerTuning.Acceleration)]
    [InlineData(0, true, false, -PlayerTuning.Acceleration)]
    [InlineData(100, false, true, 100 + PlayerTuning.Acceleration)]
    [InlineData(-100, true, false, -100 - PlayerTuning.Acceleration)]
    [InlineData(PlayerTuning.MoveSpeed - 1, false, true, PlayerTuning.MoveSpeed)]
    [InlineData(-PlayerTuning.MoveSpeed, true, false, -PlayerTuning.MoveSpeed)]
    public void AHeldDirectionAcceleratesUpToWalkingSpeed(int velocity, bool left, bool right, int expected) =>
        Assert.Equal(expected, actual: VelocityAfterOneStep(velocity, left, right));

    [Theory]
    [InlineData(300, false, false, 300 - PlayerTuning.Deceleration)]
    [InlineData(-300, false, false, -300 + PlayerTuning.Deceleration)]
    [InlineData(300, true, true, 300 - PlayerTuning.Deceleration)]
    [InlineData(10, false, false, 0)]
    [InlineData(-10, false, false, 0)]
    [InlineData(0, false, false, 0)]
    public void WithNoDirectionTheVelocityDecaysToAStop(int velocity, bool left, bool right, int expected) =>
        Assert.Equal(expected, actual: VelocityAfterOneStep(velocity, left, right));

    [Theory]
    [InlineData(300, true, false, 300 - PlayerTuning.Deceleration)]
    [InlineData(-300, false, true, -300 + PlayerTuning.Deceleration)]
    [InlineData(10, true, false, 0)] // stops before setting off the other way
    public void ReversingBrakesBeforeAccelerating(int velocity, bool left, bool right, int expected) =>
        Assert.Equal(expected, actual: VelocityAfterOneStep(velocity, left, right));
}
