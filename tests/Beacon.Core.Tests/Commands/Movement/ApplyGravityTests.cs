using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyGravityTests
{
    [Fact]
    public void AcceleratesDownwardByOneStepOfGravity()
    {
        var player = new Player();

        new ApplyGravity().Execute(player);

        Assert.Equal(ApplyGravity.Gravity * (float)FixedStepAccumulator.StepSeconds, player.VelocityY, 4);
    }

    [Fact]
    public void FallSpeedIsCapped()
    {
        var player = new Player();
        var command = new ApplyGravity();

        for (var i = 0; i < 600; i++)
        {
            command.Execute(player);
        }

        Assert.Equal(ApplyGravity.MaxFallSpeed, player.VelocityY);
    }

    [Fact]
    public void TheCappedSpeedCannotSkipOverATile() =>
        Assert.True(ApplyGravity.MaxFallSpeed * FixedStepAccumulator.StepSeconds < Beacon.Core.Models.Level.TileMap.TileSize);
}
