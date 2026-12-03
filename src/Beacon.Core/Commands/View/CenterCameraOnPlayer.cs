using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Commands.View;

/// <summary>Jumps the camera so the player is in the middle of the view.</summary>
public sealed class CenterCameraOnPlayer(Camera camera, Player player)
{
    public void Execute()
    {
        camera.Position.X = player.Position.X + player.Width / 2 - Camera.ViewWidth / 2;
        camera.Position.Y = player.Position.Y + player.Height / 2 - Camera.ViewHeight / 2;
    }
}
