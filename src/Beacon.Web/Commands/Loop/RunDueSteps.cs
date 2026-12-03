namespace Beacon.Web.Commands.Loop;

/// <summary>Runs the fixed simulation steps that have come due after this much real time.</summary>
public sealed class RunDueSteps(AccumulateFixedSteps accumulateFixedSteps, StepSimulation stepSimulation)
{
    public void Execute(double elapsedSeconds)
    {
        var due = accumulateFixedSteps.Execute(elapsedSeconds);
        for (var i = 0; i < due; i++)
        {
            stepSimulation.Execute();
        }
    }
}
