using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Tests.Commands.Movement;

public class MovePlayerHorizontallyTests
{
    private const float StartX = 100f;
    private const float Distance = Player.MoveSpeed * (float)FixedStepAccumulator.StepSeconds;

    [Theory]
    [InlineData(false, true, 1)]
    [InlineData(true, false, -1)]
    [InlineData(false, false, 0)]
    [InlineData(true, true, 0)]
    public void MovesOneStepInTheHeldDirection(bool left, bool right, int direction)
    {
        var player = new Player { X = StartX, Y = 50f };
        var input = new InputState { LeftHeld = left, RightHeld = right };

        new MovePlayerHorizontally(player, input, new ApplyMotion()).Execute();

        Assert.Equal(StartX + direction * Distance, player.X, 4);
        Assert.Equal(direction * Player.MoveSpeed, player.VelocityX);
        Assert.Equal(50f, player.Y);
    }

    [Fact]
    public void ReleasingTheKeyStopsThePlayer()
    {
        var player = new Player { X = StartX };
        var input = new InputState { RightHeld = true };
        var command = new MovePlayerHorizontally(player, input, new ApplyMotion());
        command.Execute();
        var xWhenReleased = player.X;

        input.RightHeld = false;
        command.Execute();

        Assert.Equal(xWhenReleased, player.X);
        Assert.Equal(0f, player.VelocityX);
    }
}
