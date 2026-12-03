using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Commands.View;

/// <summary>Moves the camera one fixed step toward keeping the player inside the deadzone.</summary>
public sealed class FollowPlayerWithCamera(Camera camera, Player player)
{
    public void Execute()
    {
        camera.X = Follow(camera.X, player.X + player.Width / 2f, Camera.ViewWidth, Camera.DeadzoneWidth);
        camera.Y = Follow(camera.Y, player.Y + player.Height / 2f, Camera.ViewHeight, Camera.DeadzoneHeight);
    }

    private static float Follow(float position, float focus, float viewSize, float deadzoneSize)
    {
        // The nearest camera position that has the focus inside the deadzone; unchanged if it already is.
        var target = Math.Clamp(position, focus - (viewSize + deadzoneSize) / 2f, focus - (viewSize - deadzoneSize) / 2f);
        var remaining = target - position;
        return MathF.Abs(remaining) <= Camera.SnapDistance ? target : position + remaining * Camera.FollowFactor;
    }
}
