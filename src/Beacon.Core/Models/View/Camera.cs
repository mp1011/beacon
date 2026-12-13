namespace Beacon.Core.Models.View;

/// <summary>Position is the top-left corner of the view, in whole world pixels.</summary>
public sealed class Camera : IPositioned
{
    /// <summary>The size of the world view: the screen below the HUD panel.</summary>
    public const int ViewWidth = ScreenLayout.Width;
    public const int ViewHeight = ScreenLayout.Height - ScreenLayout.HudHeight;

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
