using Beacon.Core.Interfaces.Spatial;

namespace Beacon.Core.Models.Actors;

/// <summary>Position is the top-left corner of the hitbox, in pixels; velocity is in pixels per second.</summary>
public sealed class Player : IMovable, IBounded
{
    public const float MoveSpeed = 90f;

    public int Width => 12;
    public int Height => 24;

    public float X { get; set; }
    public float Y { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
}
