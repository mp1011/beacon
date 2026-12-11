namespace Beacon.Core.Commands.View;

/// <summary>Moves the camera one fixed step toward keeping the player inside the deadzone.</summary>
public sealed class FollowPlayerWithCamera(Camera camera, Player player)
{
    public void Execute()
    {
        camera.Position.X = Follow(
            camera.Position.X,
            focus: player.BoxCentreX,
            viewSize: Camera.ViewWidth,
            deadzoneSize: Camera.DeadzoneWidth
        );
        camera.Position.Y = Follow(
            camera.Position.Y,
            focus: player.BoxCentreY,
            viewSize: Camera.ViewHeight,
            deadzoneSize: Camera.DeadzoneHeight
        );
    }

    private static int Follow(int position, int focus, int viewSize, int deadzoneSize)
    {
        // The nearest camera position that has the focus inside the deadzone; unchanged if it already is.
        var target = Math.Clamp(
            value: position,
            min: focus - (viewSize + deadzoneSize) / 2,
            max: focus - (viewSize - deadzoneSize) / 2
        );
        var remaining = target - position;
        var step = (Math.Abs(remaining) + Camera.FollowDivisor - 1) / Camera.FollowDivisor;
        return position + Math.Sign(remaining) * step;
    }
}
