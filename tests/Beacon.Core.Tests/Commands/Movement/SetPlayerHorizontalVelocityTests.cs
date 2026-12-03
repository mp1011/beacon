using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Tests.Commands.Movement;

public class SetPlayerHorizontalVelocityTests
{
    [Theory]
    [InlineData(false, true, 1)]
    [InlineData(true, false, -1)]
    [InlineData(false, false, 0)]
    [InlineData(true, true, 0)]
    public void PointsTheVelocityInTheHeldDirection(bool left, bool right, int direction)
    {
        var player = new Player { VelocityX = 123f, VelocityY = 7f };
        var input = new InputState { LeftHeld = left, RightHeld = right };

        new SetPlayerHorizontalVelocity(player, input).Execute();

        Assert.Equal(direction * Player.MoveSpeed, player.VelocityX);
        Assert.Equal(7f, player.VelocityY);
    }
}
