using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.Simulation;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Tests.Commands.Simulation;

public class StepSimulationTests
{
    [Fact]
    public void SixtyStepsWithRightHeldMovesThePlayerOneSecondOfDistance()
    {
        var player = new Player();
        var input = new InputState { RightHeld = true };
        var step = new StepSimulation(new MovePlayerHorizontally(player, input, new ApplyMotion()));

        for (var i = 0; i < 60; i++)
        {
            step.Execute();
        }

        Assert.Equal(Player.MoveSpeed, player.X, 3);
    }
}
