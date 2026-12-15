namespace Beacon.Core.Tests.Commands.Behavior;

public class TargetBesidePlayerTests
{
    private const int PlayerX = 300;
    private const int PlayerY = 200;
    private const int Reach = JawBat.OffsetBesidePlayer;

    private readonly Player _player = new();
    private readonly JawBat _seeker = new();

    public TargetBesidePlayerTests()
    {
        _player.Position.X = PlayerX;
        _player.Position.Y = PlayerY;
    }

    [Theory]
    [InlineData(10 * Reach, Reach)]
    [InlineData(Reach, Reach)]
    [InlineData(Reach / 2, Reach / 2)]
    [InlineData(0, 0)]
    [InlineData(-Reach / 2, -Reach / 2)]
    [InlineData(-10 * Reach, -Reach)]
    public void AimsAboveThePlayerOnItsOwnSideNoFurtherThanItsReach(int seekerOffset, int targetOffset)
    {
        _seeker.Position.X = PlayerX + seekerOffset;

        new TargetBesidePlayer(_player).Execute(_seeker);

        Assert.Equal(
            expected: new PixelPoint(X: PlayerX + targetOffset, Y: PlayerY - JawBat.HeightAbovePlayer),
            actual: _seeker.TargetPosition
        );
    }
}
