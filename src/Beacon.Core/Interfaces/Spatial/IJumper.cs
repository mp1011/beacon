namespace Beacon.Core.Interfaces.Spatial;

/// <summary>A body that can jump from the ground.</summary>
public interface IJumper : ICollidable
{
    /// <summary>Apex of a jump above the ground, in pixels.</summary>
    int JumpHeight { get; }
}
