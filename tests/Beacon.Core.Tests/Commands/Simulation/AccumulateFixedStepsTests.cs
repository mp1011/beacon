using Beacon.Core.Commands.Simulation;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Tests.Commands.Simulation;

public class AccumulateFixedStepsTests
{
    private readonly FixedStepAccumulator _accumulator = new();
    private readonly AccumulateFixedSteps _command;

    public AccumulateFixedStepsTests() => _command = new AccumulateFixedSteps(_accumulator);

    [Fact]
    public void AThirtiethOfASecondIsTwoSteps() => Assert.Equal(2, _command.Execute(1.0 / 30.0));

    [Fact]
    public void LeftoverTimeCarriesToTheNextFrame()
    {
        Assert.Equal(0, _command.Execute(1.0 / 120.0));
        Assert.Equal(1, _command.Execute(1.0 / 120.0));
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

        Assert.InRange(total, 599, 600);
    }

    [Fact]
    public void ALongFrameIsClampedAndTheBacklogIsDropped()
    {
        Assert.Equal(FixedStepAccumulator.MaxStepsPerFrame, _command.Execute(30.0));
        Assert.Equal(0, _command.Execute(0.0));
        Assert.Equal(1, _command.Execute(FixedStepAccumulator.StepSeconds));
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidElapsedTimeIsIgnored(double elapsed)
    {
        Assert.Equal(0, _command.Execute(elapsed));
        Assert.Equal(1, _command.Execute(FixedStepAccumulator.StepSeconds));
    }
}
