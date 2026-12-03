using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Commands.Movement;

/// <summary>Consumes a pending jump press, launching the player if grounded. A press in the air is discarded.</summary>
public sealed class StartPlayerJump(Player player, InputState input)
{
    public void Execute()
    {
        if (input.JumpPressed && player.IsGrounded)
        {
            // Solves for the speed whose stepped (not continuous) arc peaks at JumpHeight,
            // given that gravity is applied before each step's movement.
            var halfStep = ApplyGravity.Gravity * (float)FixedStepAccumulator.StepSeconds / 2;
            player.VelocityY = -(halfStep + MathF.Sqrt(halfStep * halfStep + 2 * ApplyGravity.Gravity * Player.JumpHeight));
        }

        input.JumpPressed = false;
    }
}
