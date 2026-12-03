using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyMotionTests
{
    private sealed class StubMovable : IMovable
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float VelocityX { get; set; }
        public float VelocityY { get; set; }
    }

    [Fact]
    public void IntegratesVelocityIntoPositionOverOneFixedStep()
    {
        var body = new StubMovable { X = 10f, Y = 20f, VelocityX = 120f, VelocityY = -60f };
        var dt = (float)FixedStepAccumulator.StepSeconds;

        new ApplyMotion().Execute(body);

        Assert.Equal(10f + 120f * dt, body.X, 4);
        Assert.Equal(20f - 60f * dt, body.Y, 4);
    }

    [Fact]
    public void ZeroVelocityLeavesPositionUnchanged()
    {
        var body = new StubMovable { X = 42f, Y = 17f };

        new ApplyMotion().Execute(body);

        Assert.Equal(42f, body.X);
        Assert.Equal(17f, body.Y);
    }
}
