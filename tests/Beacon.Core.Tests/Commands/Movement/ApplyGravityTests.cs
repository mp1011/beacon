using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyGravityTests
{
    [Fact]
    public void AcceleratesDownwardByOneStepOfGravity()
    {
        var player = new Player();

        new ApplyGravity().Execute(player);

        Assert.Equal(ApplyGravity.Gravity, player.Velocity.Y);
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

        Assert.Equal(ApplyGravity.MaxFallSpeed, player.Velocity.Y);
    }

    [Fact]
    public void TheCappedSpeedCannotSkipOverATile() =>
        Assert.True(ApplyGravity.MaxFallSpeed < TileMap.TileSize * IMovable.SubpixelsPerPixel);
}
