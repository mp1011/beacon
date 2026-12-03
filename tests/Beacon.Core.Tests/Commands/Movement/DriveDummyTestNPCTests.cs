using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Tests.Commands.Movement;

public class DriveDummyTestNPCTests
{
    private readonly Player _player = new() { X = 100 };
    private readonly DummyTestNPC _npc = new() { X = 100, IsGrounded = true };
    private readonly DriveDummyTestNPC _command;

    public DriveDummyTestNPCTests() => _command = new DriveDummyTestNPC(_npc, _player, new StartJump());

    [Theory]
    [InlineData(40, 1)]
    [InlineData(99, 1)]
    [InlineData(100, 0)]
    [InlineData(101, -1)]
    [InlineData(200, -1)]
    public void WalksTowardThePlayer(int npcX, int direction)
    {
        _npc.X = npcX;

        _command.Execute();

        Assert.Equal(direction * DummyTestNPC.MoveSpeed, _npc.VelocityX);
    }

    [Fact]
    public void JumpsOnceEveryThreeSeconds()
    {
        var jumpSteps = new List<int>();

        for (var step = 1; step <= 600; step++)
        {
            _npc.VelocityY = 0;
            _command.Execute();
            if (_npc.VelocityY < 0)
            {
                jumpSteps.Add(step);
            }
        }

        Assert.Equal([180, 360, 540], jumpSteps);
    }

    [Fact]
    public void AJumpDueInTheAirIsSkippedRatherThanDeferred()
    {
        var jumpSteps = new List<int>();

        for (var step = 1; step <= 360; step++)
        {
            _npc.IsGrounded = step is < 170 or > 190;
            _npc.VelocityY = 0;
            _command.Execute();
            if (_npc.VelocityY < 0)
            {
                jumpSteps.Add(step);
            }
        }

        Assert.Equal([360], jumpSteps);
    }
}
