using Beacon.Core.Models.Spatial;

namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A moving box that is stopped by solid tiles.</summary>
public interface ICollidable : IMovable, IBounded
{
    Collision Collision { get; }
}
