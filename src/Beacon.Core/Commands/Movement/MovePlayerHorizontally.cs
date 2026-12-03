using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Commands.Movement;

public sealed class MovePlayerHorizontally(Player player, InputState input, ApplyMotion applyMotion)
{
    public void Execute()
    {
        var direction = (input.RightHeld ? 1 : 0) - (input.LeftHeld ? 1 : 0);
        player.VelocityX = direction * Player.MoveSpeed;
        applyMotion.Execute(player);
    }
}
