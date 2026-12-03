namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A moving box that is stopped by solid tiles.</summary>
public interface ICollidable : IMovable, IBounded
{
    /// <summary>True when the last step's downward movement was blocked.</summary>
    bool IsGrounded { get; set; }
}
