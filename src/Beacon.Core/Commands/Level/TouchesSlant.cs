namespace Beacon.Core.Commands.Level;

/// <summary>Whether a rectangle in world pixels reaches into the filled part of a slanted floor or ceiling. Slanted platforms have none.</summary>
public sealed class TouchesSlant(FindTileShape findTileShape)
{
    public bool Execute(PixelRect area)
    {
        for (var x = area.X; x < area.X + area.Width; x++)
        {
            for (var row = TileMap.TileAt(area.Y); row <= TileMap.TileAt(area.Y + area.Height - 1); row++)
            {
                var column = TileMap.TileAt(x);
                var shape = findTileShape.Execute(new TileCoordinate(X: column, Y: row));
                var top = row * TileMap.TileSize;
                var inTile = x - column * TileMap.TileSize;
                if ((shape.Type == TileType.SlantFloor && area.Y + area.Height > top + shape.Slant.FloorAt(inTile))
                    || (shape.Type == TileType.SlantCeiling && area.Y < top + shape.Slant.CeilingAt(inTile)))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
