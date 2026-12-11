namespace Beacon.Core.Tests.Commands.Movement;

public class DriveDummyTestNPCTests
{
    private readonly Player _player = new() { BoxLeft = 100 };
    private readonly DummyTestNPC _npc = new() { BoxLeft = 100, Collision = { IsGrounded = true } };
    private readonly DriveDummyTestNPC _command;

    public DriveDummyTestNPCTests() => _command = new DriveDummyTestNPC(_npc, _player, new StartJump(new LaunchJump()));

    [Theory]
    [InlineData(40, 1)]
    [InlineData(99, 1)]
    [InlineData(100, 0)]
    [InlineData(101, -1)]
    [InlineData(200, -1)]
    public void WalksTowardThePlayer(int npcX, int direction)
    {
        _npc.BoxLeft = npcX;

        _command.Execute();

        Assert.Equal(expected: direction * DummyTestNPC.MoveSpeed, actual: _npc.Velocity.X);
    }

    [Fact]
    public void JumpsOnceEveryThreeSeconds()
    {
        var jumpSteps = new List<int>();

        for (var step = 1; step <= 600; step++)
        {
            _npc.Velocity.Y = 0;
            _command.Execute();
            if (_npc.Velocity.Y < 0)
            {
                jumpSteps.Add(step);
            }
        }

        Assert.Equal(expected: [180, 360, 540], actual: jumpSteps);
    }

    [Fact]
    public void AJumpDueInTheAirIsSkippedRatherThanDeferred()
    {
        var jumpSteps = new List<int>();

        for (var step = 1; step <= 360; step++)
        {
            _npc.Collision.IsGrounded = step is < 170 or > 190;
            _npc.Velocity.Y = 0;
            _command.Execute();
            if (_npc.Velocity.Y < 0)
            {
                jumpSteps.Add(step);
            }
        }

        Assert.Equal(expected: [360], actual: jumpSteps);
    }
}
