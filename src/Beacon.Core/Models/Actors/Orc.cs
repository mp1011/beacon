namespace Beacon.Core.Models.Actors;

/// <summary>
/// The first enemy. Position is its origin (its sprite frame's origin, between the feet) in pixels; the hitbox hangs from
/// it by <see cref="BoxOffset"/>. Unlike the player it owns its sprite, and its box is fitted to the sprite when it loads.
/// </summary>
public sealed class Orc : IWalker, ICollidable
{
    /// <summary>Subpixels per fixed step (45 px per second).</summary>
    public const int MoveSpeed = 191;

    /// <summary>Before a sprite sheet sets them: the idle frame's hitbox.</summary>
    public int Width { get; set; } = 20;
    public int Height { get; set; } = 38;
    public PixelPoint BoxOffset { get; set; } = new(-10, -38);
    int IWalker.WalkSpeed => MoveSpeed;

    /// <summary>Fixed steps of kickback left, during which the velocity set by a hit is kept.</summary>
    public int KnockbackStepsLeft { get; set; }

    /// <summary>Fixed steps left before it may start another swing.</summary>
    public int AttackCooldownStepsLeft { get; set; }

    /// <summary>Whether the current swing has already hurt the player, so one swing hits once. Cleared when a swing starts.</summary>
    public bool AttackHitRegistered { get; set; }

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
