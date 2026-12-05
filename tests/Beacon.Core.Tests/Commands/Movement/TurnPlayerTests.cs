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

        Assert.Equal(facingLeft, _player.FacingLeft);
    }

    [Theory]
    [InlineData(false, Player.MoveSpeed)]
    [InlineData(true, -Player.MoveSpeed)]
    public void SlidingWithNoDirectionHeldDoesNotTurnThePlayer(bool facingLeft, int velocity)
    {
        _player.FacingLeft = facingLeft;
        _player.Velocity.X = -velocity;

        Turn(0);

        Assert.Equal(facingLeft, _player.FacingLeft);
    }

    [Fact]
    public void TurningKeepsAnOffCentreBoxInPlaceAndMovesTheOriginAcrossIt()
    {
        _player.RightFacingBoxOffset = new PixelPoint(-4, -26);

        Turn(-1);

        Assert.Equal(96, _player.BoxLeft);
        Assert.Equal(104, _player.Position.X);

        Turn(1);

        Assert.Equal((96, 100), (_player.BoxLeft, _player.Position.X));
    }
}
