using Beacon.Core.Models.Actors;

namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the player's physics by one fixed step: gravity, then movement with tile collision.</summary>
public sealed class MovePlayer(
    Player player,
    ApplyGravity applyGravity,
    MoveWithTileCollision moveWithTileCollision)
{
    public void Execute()
    {
        applyGravity.Execute(player);
        moveWithTileCollision.Execute(player);
    }
}
