using Beacon.Core.Commands.Simulation;
using Beacon.Web.Commands.Input;
using Beacon.Web.Commands.Rendering;

namespace Beacon.Web.Commands.Loop;

/// <summary>One browser animation frame: read input, run the due simulation steps, draw.</summary>
public sealed class RunFrame(
    ReadKeyboardInput readKeyboardInput,
    AccumulateFixedSteps accumulateFixedSteps,
    StepSimulation stepSimulation,
    DrawFrame drawFrame)
{
    public void Execute(double elapsedSeconds)
    {
        readKeyboardInput.Execute();

        var due = accumulateFixedSteps.Execute(elapsedSeconds);
        for (var i = 0; i < due; i++)
        {
            stepSimulation.Execute();
        }

        drawFrame.Execute();
    }
}
