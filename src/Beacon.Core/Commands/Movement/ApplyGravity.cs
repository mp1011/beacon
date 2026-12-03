using Beacon.Core.Interfaces.Spatial;

namespace Beacon.Core.Commands.Movement;

/// <summary>Accelerates an object downward for one fixed step, up to the maximum fall speed.</summary>
public sealed class ApplyGravity
{
    /// <summary>Subpixels per fixed step, added each step: about 900 px per second squared.</summary>
    public const int Gravity = 64;

    /// <summary>Subpixels per fixed step (6 px). Must stay under one tile, or collision can be tunneled.</summary>
    public const int MaxFallSpeed = 6 * IMovable.SubpixelsPerPixel;

    public void Execute(IMovable body) =>
        body.Velocity.Y = Math.Min(body.Velocity.Y + Gravity, MaxFallSpeed);
}
