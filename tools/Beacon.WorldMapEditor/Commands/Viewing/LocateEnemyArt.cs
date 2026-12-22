namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// The screen rectangle of an enemy's frame, at its size in the game against the tiles, standing on its tile as
/// <see cref="PlaceOnTile"/> stands it: the hitbox centred, its bottom on the tile's bottom edge.
/// </summary>
public sealed class LocateEnemyArt
{
    public RectangleF Execute(WorldView view, TileCoordinate tile, SpriteFrame frame)
    {
        // In world pixels, TileMap.TileSize of them to a tile. The centring rounds as PlaceOnTile rounds it.
        var hitbox = frame.Hitbox;
        var left = tile.X * TileMap.TileSize + (TileMap.TileSize - hitbox.Width) / 2 - hitbox.X;
        var top = (tile.Y + 1) * TileMap.TileSize - hitbox.Height - hitbox.Y;
        var pixel = view.Scale / TileMap.TileSize;
        return new RectangleF(
            x: (float)view.ScreenX((double)left / TileMap.TileSize),
            y: (float)view.ScreenY((double)top / TileMap.TileSize),
            width: (float)(frame.Region.Width * pixel),
            height: (float)(frame.Region.Height * pixel)
        );
    }
}
