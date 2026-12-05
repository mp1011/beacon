namespace Beacon.Core.Commands.View;

/// <summary>Jumps the camera so the player is in the middle of the view.</summary>
public sealed class CenterCameraOnPlayer(Camera camera, Player player)
{
    public void Execute()
    {
        camera.Position.X = player.BoxCentreX - Camera.ViewWidth / 2;
        camera.Position.Y = player.BoxCentreY - Camera.ViewHeight / 2;
    }
}
