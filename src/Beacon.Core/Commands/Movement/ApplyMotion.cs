using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Commands.Movement;

/// <summary>Integrates an object's velocity into its position for one fixed simulation step.</summary>
public sealed class ApplyMotion
{
    public void Execute(IMovable body)
    {
        var dt = (float)FixedStepAccumulator.StepSeconds;
        body.X += body.VelocityX * dt;
        body.Y += body.VelocityY * dt;
    }
}
