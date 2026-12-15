namespace Beacon.Core.Tests.Interfaces.Behavior;

public class TargetSeekerExtensionsTests
{
    private readonly JawBat _seeker = new();

    [Fact]
    public void SettlingMakesWhereItIsBothHomeAndTarget()
    {
        _seeker.Position.X = 40;
        _seeker.Position.Y = 50;

        _seeker.SettleHere();

        var here = new PixelPoint(X: 40, Y: 50);
        Assert.Equal(expected: (here, here), actual: (_seeker.HomePosition, _seeker.TargetPosition));
    }

    [Theory]
    [InlineData(30, 1)]
    [InlineData(-30, -1)]
    [InlineData(0, 0)]
    public void WalksTowardsTheTargetsSide(int targetX, int direction)
    {
        _seeker.TargetPosition = new PixelPoint(X: targetX, Y: 0);

        Assert.Equal(expected: direction, actual: _seeker.WalkTowardsTarget());
        Assert.Equal(expected: direction * JawBatTuning.DriftSpeed, actual: _seeker.Velocity.X);
    }
}
