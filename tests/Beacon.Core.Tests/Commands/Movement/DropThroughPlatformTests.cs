namespace Beacon.Core.Tests.Commands.Movement;

public class DropThroughPlatformTests
{
    private readonly Player _player = new()
    {
        IsCrouching = true,
        CoyoteStepsLeft = 3,
        JumpBufferStepsLeft = 3,
        Collision = { IsGrounded = true, OnPlatform = true },
    };

    private readonly InputState _input = new() { JumpPressed = true };

    private void Drop() => new DropThroughPlatform(_player, _input).Execute();

    [Fact]
    public void MovesThePlayerIntoThePlatformAndUsesUpTheJump()
    {
        var y = _player.Position.Y;

        Drop();

        Assert.Equal(expected: y + 1, actual: _player.Position.Y);
        Assert.False(_player.Collision.IsGrounded);
        Assert.False(_player.Collision.OnPlatform);
        Assert.False(_input.JumpPressed);
        Assert.Equal(expected: (0, 0), actual: (_player.CoyoteStepsLeft, _player.JumpBufferStepsLeft));
    }

    [Theory]
    [InlineData(false, true, true)]   // no press
    [InlineData(true, false, true)]   // standing
    [InlineData(true, true, false)]   // on solid ground
    public void OtherwiseDoesNothing(bool pressed, bool crouching, bool onPlatform)
    {
        _input.JumpPressed = pressed;
        _player.IsCrouching = crouching;
        _player.Collision.OnPlatform = onPlatform;
        var y = _player.Position.Y;

        Drop();

        Assert.Equal(expected: y, actual: _player.Position.Y);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(expected: pressed, actual: _input.JumpPressed);
    }
}
