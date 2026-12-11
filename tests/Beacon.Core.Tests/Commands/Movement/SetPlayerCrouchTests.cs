namespace Beacon.Core.Tests.Commands.Movement;

public class SetPlayerCrouchTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void CrouchesOnlyWithDownHeldOnTheGround(bool down, bool grounded, bool expected)
    {
        var player = new Player { Collision = { IsGrounded = grounded }, IsCrouching = !expected };

        new SetPlayerCrouch(player, new InputState { DownHeld = down }).Execute();

        Assert.Equal(expected, actual: player.IsCrouching);
    }
}
