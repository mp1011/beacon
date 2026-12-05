namespace Beacon.Core.Tests.Commands.Movement;

public class TurnPlayerTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };

    private void Turn(int velocity)
    {
        _player.Velocity.X = velocity;
        new TurnPlayer(_player).Execute();
    }

    [Fact]
    public void ThePlayerFacesTheWayTheyWalk()
    {
        Turn(-Player.MoveSpeed);
        Assert.True(_player.FacingLeft);

        Turn(Player.MoveSpeed);
        Assert.False(_player.FacingLeft);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AStillPlayerKeepsTheirFacing(bool facingLeft)
    {
        _player.FacingLeft = facingLeft;

        Turn(0);

        Assert.Equal(facingLeft, _player.FacingLeft);
    }

    [Fact]
    public void TurningKeepsAnOffCentreBoxInPlaceAndMovesTheOriginAcrossIt()
    {
        _player.RightFacingBoxOffset = new PixelPoint(-4, -26);

        Turn(-Player.MoveSpeed);

        Assert.Equal(96, _player.BoxLeft);
        Assert.Equal(104, _player.Position.X);

        Turn(Player.MoveSpeed);

        Assert.Equal((96, 100), (_player.BoxLeft, _player.Position.X));
    }
}
