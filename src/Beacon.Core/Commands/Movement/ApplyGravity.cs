using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Commands.Movement;

/// <summary>Accelerates an object downward for one fixed step, up to the maximum fall speed.</summary>
public sealed class ApplyGravity
{
    /// <summary>Downward acceleration in pixels per second squared.</summary>
    public const float Gravity = 900f;

    /// <summary>Pixels per second. Must stay under one tile per fixed step, or collision can be tunneled.</summary>
    public const float MaxFallSpeed = 360f;

    public void Execute(IMovable body) =>
        body.VelocityY = MathF.Min(body.VelocityY + Gravity * (float)FixedStepAccumulator.StepSeconds, MaxFallSpeed);
}
