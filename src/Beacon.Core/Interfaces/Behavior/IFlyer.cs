namespace Beacon.Core.Interfaces.Behavior;

/// <summary>
/// A <see cref="ITargetSeeker"/> that holds its height by flapping (see <see cref="FlapWings"/>) while it plays
/// <see cref="EnemyAnimations.Flying"/>. Its flying states flap it; gravity does the rest.
/// </summary>
public interface IFlyer : ITargetSeeker
{
    /// <summary>Index of the Flying frame on which a flap lifts it.</summary>
    int FlapFrame { get; }

    /// <summary>The upward speed a flap sets, in subpixels per fixed step.</summary>
    int FlapBoost { get; }

    /// <summary>Fixed steps per Flying frame: at its fastest flap, level with its target, and at its slowest.</summary>
    int MinFlapDuration { get; }
    int HoverFlapDuration { get; }
    int MaxFlapDuration { get; }

    /// <summary>Each this many pixels below (above) its target shortens (lengthens) a Flying frame by one step.</summary>
    int PixelsPerFlapStep { get; }

    /// <summary>Whether the current showing of <see cref="FlapFrame"/> has already lifted it.</summary>
    bool HasFlapped { get; set; }
}
