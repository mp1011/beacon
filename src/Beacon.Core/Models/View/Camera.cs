using Beacon.Core.Interfaces.Spatial;

namespace Beacon.Core.Models.View;

/// <summary>Position is the top-left corner of the view, in world pixels.</summary>
public sealed class Camera : IPositioned
{
    public const int ViewWidth = 320;
    public const int ViewHeight = 180;

    /// <summary>Size of the central rectangle the player can move in without moving the camera.</summary>
    public const float DeadzoneWidth = 48f;
    public const float DeadzoneHeight = 64f;

    /// <summary>
    /// Fraction of the remaining distance covered each fixed step, in (0, 1] so it cannot overshoot.
    /// A walking player leads the camera by <c>stepDistance * (1 - factor) / factor</c> past the deadzone (6 px here);
    /// keep that a whole number or the player shimmers on screen.
    /// </summary>
    public const float FollowFactor = 0.2f;

    /// <summary>Remaining distance in pixels at which the camera lands on its target instead of creeping toward it.</summary>
    public const float SnapDistance = 0.5f;

    public float X { get; set; }
    public float Y { get; set; }

    /// <summary>Position snapped to whole virtual pixels for drawing. Halves round up so scrolling steps evenly.</summary>
    public int PixelX => (int)MathF.Floor(X + 0.5f);
    public int PixelY => (int)MathF.Floor(Y + 0.5f);

    /// <summary>
    /// Column of the view at which to draw a moving object. It rounds the distance from the camera, so an object
    /// keeping pace with the camera holds still; halves round down so whole world pixels stay aligned with tiles.
    /// </summary>
    public int ScreenX(float worldX) => (int)MathF.Ceiling(worldX - X - 0.5f);

    /// <summary>Row of the view at which to draw a moving object.</summary>
    public int ScreenY(float worldY) => (int)MathF.Ceiling(worldY - Y - 0.5f);
}
