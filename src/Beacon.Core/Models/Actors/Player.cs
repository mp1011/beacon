namespace Beacon.Core.Models.Actors;

/// <summary>
/// Position is the player's origin (its sprite frame's origin, between the feet) in pixels; the hitbox hangs from it by
/// <see cref="BoxOffset"/>. Velocity is in subpixels per fixed step.
/// </summary>
public sealed class Player : IWalker, IJumper
{
    /// <summary>Subpixels per fixed step: about 1.5 px, or 90 px per second.</summary>
    public const int MoveSpeed = 383;

    /// <summary>Apex of a jump above the ground, in pixels. Clears a three-tile step.</summary>
    public const int JumpHeight = 52;

    public int Width => 12;
    public int Height => 24;

    /// <summary>Before a sprite sheet sets it: the box's bottom-centre is on the position.</summary>
    public static readonly PixelPoint DefaultBoxOffset = new(-6, -24);

    /// <summary>Set from the sprite sheet's hitbox and origin when the sheet loads.</summary>
    public PixelPoint BoxOffset { get; set; } = DefaultBoxOffset;
    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
