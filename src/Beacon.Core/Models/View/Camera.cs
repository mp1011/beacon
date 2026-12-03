using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Spatial;

namespace Beacon.Core.Models.View;

/// <summary>Position is the top-left corner of the view, in whole world pixels.</summary>
public sealed class Camera : IPositioned
{
    public const int ViewWidth = 320;
    public const int ViewHeight = 180;

    /// <summary>Size of the central rectangle the player can move in without moving the camera.</summary>
    public const int DeadzoneWidth = 48;
    public const int DeadzoneHeight = 64;

    /// <summary>
    /// Each fixed step covers one part in this many of the remaining distance, rounded up to a whole pixel,
    /// so the camera always arrives and never overshoots.
    /// </summary>
    public const int FollowDivisor = 5;

    public IntVector Position { get; } = new();
}
