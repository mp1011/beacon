namespace Beacon.Core.Models.Spatial;

/// <summary>What a body is touching.</summary>
public sealed class Collision
{
    /// <summary>True when the last step's downward movement was blocked.</summary>
    public bool IsGrounded { get; set; }

    /// <summary>True when grounded with only platforms underneath, so there is nothing to stop a drop.</summary>
    public bool OnPlatform { get; set; }

    /// <summary>True when the last step's upward movement was blocked.</summary>
    public bool HitCeiling { get; set; }

    /// <summary>True when the last step's sideways movement was blocked.</summary>
    public bool HitWall { get; set; }
}
