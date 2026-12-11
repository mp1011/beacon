namespace Beacon.Core.Models.Actors;

/// <summary>A placeholder NPC with no sprite. Its position is the bottom-centre of its box; velocity is as for <see cref="Player"/>.</summary>
public sealed class DummyTestNPC : IWalker, IJumper
{
    /// <summary>Subpixels per fixed step (45 px per second). Under one pixel, so it cannot overshoot its target.</summary>
    public const int MoveSpeed = 191;

    public const int JumpHeight = 52;

    /// <summary>Three seconds of fixed steps.</summary>
    public const int JumpIntervalSteps = (int)(3 / FixedStepAccumulator.StepSeconds + 0.5);

    public int Width => 12;
    public int Height => 24;
    public PixelPoint BoxOffset => new(X: -Width / 2, Y: -Height);
    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();

    public int StepsUntilJump { get; set; } = JumpIntervalSteps;
}
