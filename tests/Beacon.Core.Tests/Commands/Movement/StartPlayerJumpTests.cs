namespace Beacon.Core.Tests.Commands.Movement;

public class StartPlayerJumpTests
{
    private readonly Player _player = new();
    private readonly InputState _input = new();

    /// <summary>Runs one step's jump handling and says whether it launched the player.</summary>
    private bool Step(bool grounded, bool pressed = false)
    {
        _player.Collision.IsGrounded = grounded;
        _player.Velocity.Y = 0;
        _input.JumpPressed = pressed;

        new StartPlayerJump(_player, _input, new LaunchJump()).Execute();

        Assert.False(_input.JumpPressed);
        return _player.Velocity.Y < 0;
    }

    private void Airborne(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            Assert.False(Step(grounded: false));
        }
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void JumpsWhenPressedWhileGrounded(bool pressed, bool grounded, bool jumps) =>
        Assert.Equal(expected: jumps, actual: Step(grounded, pressed));

    [Theory]
    [InlineData(1, true)]
    [InlineData(PlayerTuning.CoyoteSteps, true)]
    [InlineData(PlayerTuning.CoyoteSteps + 1, false)]
    public void APressShortlyAfterLeavingTheGroundStillJumps(int airborneStep, bool jumps)
    {
        Step(grounded: true);
        Airborne(airborneStep - 1);

        Assert.Equal(expected: jumps, actual: Step(grounded: false, pressed: true));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(PlayerTuning.JumpBufferSteps, true)]
    [InlineData(PlayerTuning.JumpBufferSteps + 1, false)]
    public void APressShortlyBeforeLandingJumpsOnLanding(int stepsBeforeLanding, bool jumps)
    {
        Assert.False(Step(grounded: false, pressed: true));
        Airborne(stepsBeforeLanding - 1);

        Assert.Equal(expected: jumps, actual: Step(grounded: true));
    }

    [Fact]
    public void OnePressJumpsOnlyOnce()
    {
        Assert.True(Step(grounded: true, pressed: true));

        Assert.False(Step(grounded: true));
    }

    [Fact]
    public void AJumpUsesUpTheTimeAllowedAfterLeavingTheGround()
    {
        Assert.True(Step(grounded: true, pressed: true));

        Assert.False(Step(grounded: false, pressed: true));
    }
}
