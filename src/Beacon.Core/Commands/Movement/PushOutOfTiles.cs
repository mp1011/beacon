namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body whose box overlaps solid tiles, because its frame changed, by the smallest whole number of pixels along
/// one axis that leaves it clear, up to one tile. On a tie it goes sideways before up or down, away from where the body
/// faces first, and down before up. Sideways it follows a slanted floor. With no clear spot it is left where it is (see <see cref="MoveWithTileCollision"/>).
/// </summary>
public sealed class PushOutOfTiles(FindBlockingTiles findBlockingTiles, StepAlongFloor stepAlongFloor)
{
    public void Execute(ICollidable body, bool facingLeft)
    {
        if (IsClear(body))
        {
            return;
        }

        var away = facingLeft ? 1 : -1;

        // In order of preference.
        (int X, int Y)[] directions = [(away, 0), (-away, 0), (0, 1), (0, -1)];
        for (var distance = 1; distance <= TileMap.TileSize; distance++)
        {
            foreach (var (x, y) in directions)
            {
                var (fromX, fromY) = (body.Position.X, body.Position.Y);
                Move(body, x: x * distance, y: y * distance);
                if (IsClear(body))
                {
                    if (x != 0)
                    {
                        body.Subpixel.X = 0;
                    }
                    else
                    {
                        body.Subpixel.Y = 0;
                    }

                    return;
                }

                (body.Position.X, body.Position.Y) = (fromX, fromY);
            }
        }
    }

    private bool IsClear(ICollidable body) =>
        findBlockingTiles.Execute(originX: body.Position.X, from: body.WorldBox, area: body.WorldBox).Count == 0;

    private void Move(ICollidable body, int x, int y)
    {
        for (var step = 0; step < Math.Abs(x); step++)
        {
            stepAlongFloor.Execute(body, direction: Math.Sign(x), body.Collision.IsGrounded);
        }

        body.Position.Y += y;
    }
}
