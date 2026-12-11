namespace Beacon.Core.Tests.Commands.Simulation;

public class AccumulateFixedStepsTests
{
    private readonly FixedStepAccumulator _accumulator = new();
    private readonly AccumulateFixedSteps _command;

    public AccumulateFixedStepsTests() => _command = new AccumulateFixedSteps(_accumulator);

    [Fact]
    public void AThirtiethOfASecondIsTwoSteps() => Assert.Equal(expected: 2, actual: _command.Execute(1.0 / 30.0));

    [Fact]
    public void LeftoverTimeCarriesToTheNextFrame()
    {
        Assert.Equal(expected: 0, actual: _command.Execute(1.0 / 120.0));
        Assert.Equal(expected: 1, actual: _command.Execute(1.0 / 120.0));
    }

    [Theory]
    [InlineData(60)]
    [InlineData(75)]
    [InlineData(144)]
    public void TenSecondsOfFramesYieldsSixHundredStepsAtAnyRefreshRate(int framesPerSecond)
    {
        var total = 0;
        for (var i = 0; i < framesPerSecond * 10; i++)
        {
            total += _command.Execute(1.0 / framesPerSecond);
        }

        Assert.InRange(actual: total, low: 599, high: 600);
    }

    [Fact]
    public void ALongFrameIsClampedAndTheBacklogIsDropped()
    {
        Assert.Equal(expected: FixedStepAccumulator.MaxStepsPerFrame, actual: _command.Execute(30.0));
        Assert.Equal(expected: 0, actual: _command.Execute(0.0));
        Assert.Equal(expected: 1, actual: _command.Execute(FixedStepAccumulator.StepSeconds));
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidElapsedTimeIsIgnored(double elapsed)
    {
        Assert.Equal(expected: 0, actual: _command.Execute(elapsed));
        Assert.Equal(expected: 1, actual: _command.Execute(FixedStepAccumulator.StepSeconds));
    }
}
