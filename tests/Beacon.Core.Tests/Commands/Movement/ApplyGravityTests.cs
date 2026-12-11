namespace Beacon.Core.Tests.Commands.Movement;

public class ApplyGravityTests
{
    [Fact]
    public void AcceleratesDownwardByOneStepOfGravity()
    {
        var player = new Player();

        new ApplyGravity().Execute(player);

        Assert.Equal(expected: ApplyGravity.Gravity, actual: player.Velocity.Y);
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

        Assert.Equal(expected: ApplyGravity.MaxFallSpeed, actual: player.Velocity.Y);
    }

    [Fact]
    public void TheCappedSpeedCannotSkipOverATile() =>
        Assert.True(ApplyGravity.MaxFallSpeed < TileMap.TileSize * IMovable.SubpixelsPerPixel);
}
