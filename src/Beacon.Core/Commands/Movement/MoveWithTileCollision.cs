namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body by its velocity for one fixed step, X then Y, stopping its box flush against solid tiles.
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
        body.Collision.HitWall = false;
        body.AddSubpixels(amountX: body.Velocity.X, amountY: 0);
        var hits = findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height);
        if (hits.Count > 0 && body.Velocity.X != 0)
        {
            body.BoxLeft = body.Velocity.X > 0
                ? hits.Min(t => t.X) * TileMap.TileSize - body.Width
                : (hits.Max(t => t.X) + 1) * TileMap.TileSize;
            body.Subpixel.X = 0;
            body.Velocity.X = 0;
            body.Collision.HitWall = true;
        }
        else if (body.Velocity.X != 0 && IsAgainstWall(body))
        {
            // A speed too low to change pixel would otherwise build up into a wall the body is already touching.
            body.Subpixel.X = 0;
            body.Velocity.X = 0;
            body.Collision.HitWall = true;
        }
    }

    private bool IsAgainstWall(ICollidable body)
    {
        var column = body.Velocity.X > 0 ? body.BoxRight : body.BoxLeft - 1;
        return findSolidTiles.Execute(left: column, body.BoxTop, width: 1, body.Height).Count > 0;
    }

    private void MoveVertically(ICollidable body)
    {
        body.Collision.IsGrounded = false;
        body.Collision.HitCeiling = false;
        body.AddSubpixels(amountX: 0, amountY: body.Velocity.Y);
        var hits = findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height);
        if (hits.Count > 0 && body.Velocity.Y != 0)
        {
            body.Collision.IsGrounded = body.Velocity.Y > 0;
            body.Collision.HitCeiling = body.Velocity.Y < 0;
            body.BoxTop = body.Velocity.Y > 0
                ? hits.Min(t => t.Y) * TileMap.TileSize - body.Height
                : (hits.Max(t => t.Y) + 1) * TileMap.TileSize;
            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }
        else if (body.Velocity.Y >= 0 && findSolidTiles.Execute(
            body.BoxLeft,
            top: body.BoxBottom,
            body.Width,
            height: 1
        ).Count > 0)
        {
            // Gravity alone does not change the pixel every step, so resting on a floor is detected directly.
            body.Collision.IsGrounded = true;
            body.Subpixel.Y = 0;
            body.Velocity.Y = 0;
        }
    }
}
