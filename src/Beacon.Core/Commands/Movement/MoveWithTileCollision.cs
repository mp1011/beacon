using Beacon.Core.Commands.Level;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body by its velocity for one fixed step, X then Y, stopping it flush against solid tiles.
/// Collision uses whole pixels only. Assumes each axis moves less than one tile per step.
/// </summary>
public sealed class MoveWithTileCollision(FindSolidTiles findSolidTiles)
{
    public void Execute(ICollidable body)
    {
        MoveHorizontally(body);
        MoveVertically(body);
    }

    private void MoveHorizontally(ICollidable body)
    {
        body.AddSubpixels(body.VelocityX, 0);
        var hits = findSolidTiles.Execute(body.X, body.Y, body.Width, body.Height);
        if (hits.Count > 0 && body.VelocityX != 0)
        {
            body.X = body.VelocityX > 0
                ? hits.Min(t => t.X) * TileMap.TileSize - body.Width
                : (hits.Max(t => t.X) + 1) * TileMap.TileSize;
            body.SubpixelX = 0;
            body.VelocityX = 0;
        }
    }

    private void MoveVertically(ICollidable body)
    {
        body.IsGrounded = false;
        body.AddSubpixels(0, body.VelocityY);
        var hits = findSolidTiles.Execute(body.X, body.Y, body.Width, body.Height);
        if (hits.Count > 0 && body.VelocityY != 0)
        {
            body.IsGrounded = body.VelocityY > 0;
            body.Y = body.VelocityY > 0
                ? hits.Min(t => t.Y) * TileMap.TileSize - body.Height
                : (hits.Max(t => t.Y) + 1) * TileMap.TileSize;
            body.SubpixelY = 0;
            body.VelocityY = 0;
        }
        else if (body.VelocityY >= 0 && findSolidTiles.Execute(body.X, body.Y + body.Height, body.Width, 1).Count > 0)
        {
            // Gravity alone does not change the pixel every step, so resting on a floor is detected directly.
            body.IsGrounded = true;
            body.SubpixelY = 0;
            body.VelocityY = 0;
        }
    }
}
