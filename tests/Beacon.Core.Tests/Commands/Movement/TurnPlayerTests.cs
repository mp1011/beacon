namespace Beacon.Core.Tests.Commands.Movement;

public class TurnPlayerTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };

    private void Turn(int direction)
    {
        var input = new InputState { LeftHeld = direction < 0, RightHeld = direction > 0 };
        new TurnPlayer(_player, input).Execute();
    }

    [Fact]
    public void ThePlayerFacesTheHeldDirection()
    {
        Turn(-1);
        Assert.True(_player.FacingLeft);

        Turn(1);
        Assert.False(_player.FacingLeft);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WithNoDirectionHeldThePlayerKeepsTheirFacing(bool facingLeft)
    {
        _player.FacingLeft = facingLeft;

        Turn(0);

        Assert.Equal(expected: facingLeft, actual: _player.FacingLeft);
    }

    [Theory]
    [InlineData(false, PlayerTuning.MoveSpeed)]
    [InlineData(true, -PlayerTuning.MoveSpeed)]
    public void SlidingWithNoDirectionHeldDoesNotTurnThePlayer(bool facingLeft, int velocity)
    {
        _player.FacingLeft = facingLeft;
        _player.Velocity.X = -velocity;

        Turn(0);

        Assert.Equal(expected: facingLeft, actual: _player.FacingLeft);
    }

    [Fact]
    public void TurningKeepsAnOffCentreBoxInPlaceAndMovesTheOriginAcrossIt()
    {
        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 24, offsetX: -4, offsetY: -26));

        Turn(-1);

        Assert.Equal(expected: 96, actual: _player.BoxLeft);
        Assert.Equal(expected: 104, actual: _player.Position.X);

        Turn(1);

        Assert.Equal(expected: (96, 100), actual: (_player.BoxLeft, _player.Position.X));
    }
}
