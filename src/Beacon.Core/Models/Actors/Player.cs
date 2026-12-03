using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Spatial;

namespace Beacon.Core.Models.Actors;

/// <summary>Position is the top-left corner of the hitbox, in pixels; velocity is in subpixels per fixed step.</summary>
public sealed class Player : IWalker, IJumper
{
    /// <summary>Subpixels per fixed step: about 1.5 px, or 90 px per second.</summary>
    public const int MoveSpeed = 383;

    /// <summary>Apex of a jump above the ground, in pixels. Clears a three-tile step.</summary>
    public const int JumpHeight = 52;

    public int Width => 12;
    public int Height => 24;
    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
