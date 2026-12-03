using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Commands.Movement;

/// <summary>Consumes a pending jump press, launching the player if grounded. A press in the air is discarded.</summary>
public sealed class StartPlayerJump(Player player, InputState input, StartJump startJump)
{
    public void Execute()
    {
        if (input.JumpPressed)
        {
            startJump.Execute(player);
        }

        input.JumpPressed = false;
    }
}
