using Beacon.Core.Interfaces.Spatial;

namespace Beacon.Core.Models.Actors;

/// <summary>Position is the top-left corner of the hitbox, in pixels; velocity is in pixels per second.</summary>
public sealed class Player : ICollidable
{
    public const float MoveSpeed = 90f;

    /// <summary>Apex of a jump above the ground, in pixels. Clears a three-tile step.</summary>
    public const float JumpHeight = 52f;

    public int Width => 12;
    public int Height => 24;

    public float X { get; set; }
    public float Y { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public bool IsGrounded { get; set; }
}
