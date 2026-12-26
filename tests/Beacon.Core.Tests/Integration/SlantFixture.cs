namespace Beacon.Core.Tests.Integration;

/// <summary>Bodies on a map to lay slanted ground on. The ground of most tests is a row of tiles at Y 10.</summary>
public abstract class SlantFixture
{
    protected const int Tile = TileMap.TileSize;
    protected const int GroundRow = 10;
    protected const int Speed = 383;

    protected TileMap Map { get; } = TestTileMaps.Open(left: -40, top: -40, width: 80, height: 80);

    protected static Orc Body(int width, int offsetX, int x, int bottom)
    {
        var orc = new Orc();
        orc.Sprite.Wear(TestSpriteSheets.Boxed(width, height: 30, offsetX: offsetX));
        orc.Position.X = x;
        orc.Position.Y = bottom;
        return orc;
    }

    protected void Step(ICollidable body) =>
        new MoveBody(new ApplyGravity(), moveWithTileCollision: Map.Collider()).Execute(body);

    /// <summary>Settles a body on the ground, then walks it a step at a time, giving the checks each step.</summary>
    protected void Walk(ICollidable body, int velocityX, int steps, Action check)
    {
        Step(body);
        for (var step = 0; step < steps; step++)
        {
            body.Velocity.X = velocityX;
            Step(body);
            check();
        }
    }

    /// <summary>
    /// Lays ground whose top follows the given heights, in quarter tiles above the ground row, one per tile edge. Returns
    /// the world Y of the ground in a pixel column.
    /// </summary>
    protected Func<int, int> Lay(TileType type, params int[] heights)
    {
        int HeightAt(int edge) => heights[Math.Clamp(value: edge, min: 0, max: heights.Length - 1)];
        for (var x = -20; x < 30; x++)
        {
            var (left, right) = (HeightAt(x), HeightAt(x + 1));
            var row = (int)Math.Floor(Math.Min(left, right) / 4.0);
            if (left != right)
            {
                Map.SetSlant(x, y: GroundRow - 1 - row, type, left: left / 4.0 - row, right: right / 4.0 - row);
            }

            for (var y = GroundRow - row; y < GroundRow + 3; y++)
            {
                Map.SetSolid(x, y);
            }
        }

        return pixel =>
        {
            var x = TileMap.TileAt(pixel);
            var along = (pixel - x * Tile + 0.5) / Tile;
            var height = HeightAt(x) + (HeightAt(x + 1) - HeightAt(x)) * along;
            return (int)Math.Floor(GroundRow * Tile - height * Tile / 4);
        };
    }
}
