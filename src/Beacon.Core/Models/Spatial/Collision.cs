namespace Beacon.Core.Models.Spatial;

/// <summary>What a body is touching.</summary>
public sealed class Collision
{
    /// <summary>True when the last step's downward movement was blocked.</summary>
    public bool IsGrounded { get; set; }
}
