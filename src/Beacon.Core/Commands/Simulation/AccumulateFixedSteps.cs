using Beacon.Core.Models.Time;

namespace Beacon.Core.Commands.Simulation;

/// <summary>Banks elapsed real time and returns how many fixed steps are now due.</summary>
public sealed class AccumulateFixedSteps(FixedStepAccumulator accumulator)
{
    public int Execute(double elapsedSeconds)
    {
        if (!double.IsFinite(elapsedSeconds) || elapsedSeconds <= 0)
        {
            return 0;
        }

        accumulator.PendingSeconds += elapsedSeconds;
        var due = Math.Floor(accumulator.PendingSeconds / FixedStepAccumulator.StepSeconds);

        // A long frame (e.g. a backgrounded tab) must not cause a spiral of catch-up steps.
        if (due > FixedStepAccumulator.MaxStepsPerFrame)
        {
            accumulator.PendingSeconds = 0;
            return FixedStepAccumulator.MaxStepsPerFrame;
        }

        accumulator.PendingSeconds -= due * FixedStepAccumulator.StepSeconds;
        return (int)due;
    }
}
