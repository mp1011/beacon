using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Models.Actors;

/// <summary>A placeholder NPC. Position and velocity are as for <see cref="Player"/>.</summary>
public sealed class DummyTestNPC : IWalker, IJumper
{
    /// <summary>Subpixels per fixed step (45 px per second). Under one pixel, so it cannot overshoot its target.</summary>
    public const int MoveSpeed = 191;

    public const int JumpHeight = 52;

    /// <summary>Three seconds of fixed steps.</summary>
    public const int JumpIntervalSteps = (int)(3 / FixedStepAccumulator.StepSeconds + 0.5);

    public int Width => 12;
    public int Height => 24;
    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public int X { get; set; }
    public int Y { get; set; }
    public sbyte SubpixelX { get; set; }
    public sbyte SubpixelY { get; set; }
    public int VelocityX { get; set; }
    public int VelocityY { get; set; }
    public bool IsGrounded { get; set; }

    public int StepsUntilJump { get; set; } = JumpIntervalSteps;
}
