using Beacon.Core.Commands.Level;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body by its velocity for one fixed step, X then Y, stopping it flush against solid tiles.
/// Assumes each axis moves less than one tile per step.
/// </summary>
public sealed class MoveWithTileCollision(FindSolidTiles findSolidTiles)
{
    public void Execute(ICollidable body)
    {
        var dt = (float)FixedStepAccumulator.StepSeconds;

        body.X += body.VelocityX * dt;
        var hits = findSolidTiles.Execute(body.X, body.Y, body.Width, body.Height);
        if (hits.Count > 0 && body.VelocityX != 0)
        {
            body.X = body.VelocityX > 0
                ? hits.Min(t => t.X) * TileMap.TileSize - body.Width
                : (hits.Max(t => t.X) + 1) * TileMap.TileSize;
            body.VelocityX = 0;
        }

        body.IsGrounded = false;
        body.Y += body.VelocityY * dt;
        hits = findSolidTiles.Execute(body.X, body.Y, body.Width, body.Height);
        if (hits.Count > 0 && body.VelocityY != 0)
        {
            body.IsGrounded = body.VelocityY > 0;
            body.Y = body.VelocityY > 0
                ? hits.Min(t => t.Y) * TileMap.TileSize - body.Height
                : (hits.Max(t => t.Y) + 1) * TileMap.TileSize;
            body.VelocityY = 0;
        }
    }
}
