using Beacon.Core.Interfaces.Spatial;

namespace Beacon.Core.Commands.Movement;

/// <summary>Advances one body's physics by one fixed step: gravity, then movement with tile collision.</summary>
public sealed class MoveBody(ApplyGravity applyGravity, MoveWithTileCollision moveWithTileCollision)
{
    public void Execute(ICollidable body)
    {
        applyGravity.Execute(body);
        moveWithTileCollision.Execute(body);
    }
}
