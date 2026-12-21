namespace Beacon.Core.Tests.Commands.Movement;

public class AccelerateWalkTests
{
    private const int Acceleration = 7;

    private readonly Scittertooth _walker = new() { MoveSpeed = 100 };

    private void Step(int direction) => new AccelerateWalk().Execute(walker: _walker, direction, Acceleration);

    [Fact]
    public void SpeedsUpByTheAccelerationAStepUpToTheWalkSpeed()
    {
        var speeds = new List<int>();
        for (var i = 0; i < 20; i++)
        {
            Step(1);
            speeds.Add(_walker.Velocity.X);
        }

        Assert.Equal(
            expected: (Acceleration, 2 * Acceleration, 100),
            actual: (speeds[0], speeds[1], speeds[^1])
        );
        Assert.All(collection: speeds, action: speed => Assert.InRange(actual: speed, low: 0, high: 100));
    }

    [Fact]
    public void ReversingSlowsToAStopBeforeSpeedingUpTheOtherWay()
    {
        _walker.Velocity.X = 100;
        var speeds = new List<int>();

        for (var i = 0; i < 40; i++)
        {
            Step(-1);
            speeds.Add(_walker.Velocity.X);
        }

        var changes = speeds.Select((now, index) => Math.Abs(now - (index == 0 ? 100 : speeds[index - 1])));
        Assert.True(changes.All(change => change <= Acceleration));
        Assert.Contains(expected: 0, collection: speeds);
        Assert.Equal(expected: -100, actual: speeds[^1]);
    }

    [Fact]
    public void ZeroSlowsToAStandstill()
    {
        _walker.Velocity.X = -20;

        for (var i = 0; i < 5; i++)
        {
            Step(0);
        }

        Assert.Equal(expected: 0, actual: _walker.Velocity.X);
    }

    [Fact]
    public void ASpeedAboveTheWalkSpeedIsBroughtDownByTheAcceleration()
    {
        _walker.Velocity.X = 100 + 3 * Acceleration;

        Step(1);

        Assert.Equal(expected: 100 + 2 * Acceleration, actual: _walker.Velocity.X);
    }
}
