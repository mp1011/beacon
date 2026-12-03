using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Commands.View;

/// <summary>Jumps the camera so the player is in the middle of the view.</summary>
public sealed class CenterCameraOnPlayer(Camera camera, Player player)
{
    public void Execute()
    {
        camera.X = player.X + player.Width / 2f - Camera.ViewWidth / 2f;
        camera.Y = player.Y + player.Height / 2f - Camera.ViewHeight / 2f;
    }
}
