namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body whose box overlaps solid tiles, because its frame changed, by the smallest whole number of pixels along
/// one axis that leaves it clear, up to one tile. On a tie it goes sideways before up or down, away from where the body
/// faces first, and down before up. With no clear spot it is left where it is (see <see cref="MoveWithTileCollision"/>).
/// </summary>
public sealed class PushOutOfTiles(FindSolidTiles findSolidTiles)
{
    public void Execute(ICollidable body, bool facingLeft)
    {
        if (IsClear(body, x: 0, y: 0))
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
                if (IsClear(body, x: x * distance, y: y * distance))
                {
                    Move(body, x: x * distance, y: y * distance);
                    return;
                }
            }
        }
    }

    private bool IsClear(IBounded body, int x, int y) =>
        findSolidTiles.Execute(left: body.BoxLeft + x, top: body.BoxTop + y, body.Width, body.Height).Count == 0;

    private static void Move(ICollidable body, int x, int y)
    {
        if (x != 0)
        {
            body.Position.X += x;
            body.Subpixel.X = 0;
        }
        else
        {
            body.Position.Y += y;
            body.Subpixel.Y = 0;
        }
    }
}
