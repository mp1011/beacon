namespace Beacon.Core.Tests.Commands.Movement;

public class CalculateStoppingDistanceTests
{
    private readonly CalculateStoppingDistance _calculate = new();

    [Theory]
    [InlineData(2, 1)]
    [InlineData(37, 3)]
    [InlineData(150, 8)]
    [InlineData(187, 8)]
    [InlineData(500, 8)]
    public void NeverFallsShortOfWhatSteppingDownTheSpeedCovers(int speed, int deceleration)
    {
        var travelled = 0L;
        for (var v = speed; v > 0; v -= deceleration)
        {
            travelled += v;
        }

        var distance = _calculate.Execute(speed, deceleration);

        var travelledPixels = travelled / IMovable.SubpixelsPerPixel;
        Assert.InRange(actual: distance, low: travelledPixels, high: travelledPixels + 1);
        Assert.True(distance * IMovable.SubpixelsPerPixel >= travelled);
    }

    [Fact]
    public void ADoubledSpeedAtLeastTriplesTheDistance()
    {
        var slow = _calculate.Execute(speed: 200, deceleration: 4);
        var fast = _calculate.Execute(speed: 400, deceleration: 4);

        Assert.True(fast >= 3 * slow);
    }

    [Fact]
    public void ADirectionDoesNotMatter()
    {
        Assert.Equal(
            expected: _calculate.Execute(speed: 90, deceleration: 4),
            actual: _calculate.Execute(speed: -90, deceleration: 4)
        );
    }
}
