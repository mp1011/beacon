namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A moving box that is stopped by solid tiles.</summary>
public interface ICollidable : IMovable, IBounded
{
    Collision Collision { get; }

    /// <summary>Whether other actors are stopped by it, and it by them. Solid tiles stop it either way.</summary>
    bool CollidesWithActors => true;
}
