namespace Beacon.Core.Models.Time;

/// <summary>Real time received from the host that has not been simulated yet.</summary>
public sealed class FixedStepAccumulator
{
    public const int StepsPerSecond = 60;

    public const double StepSeconds = 1.0 / StepsPerSecond;

    /// <summary>Upper bound on catch-up steps for a single frame.</summary>
    public const int MaxStepsPerFrame = 5;

    public double PendingSeconds { get; set; }
}
