namespace Beacon.Core.Commands.Level;

/// <summary>Places a body at rest on a tile: its box centred, bottom on the tile's bottom edge.</summary>
public sealed class PlaceOnTile
{
    public void Execute(ICollidable body, TileCoordinate tile)
    {
        body.BoxLeft = tile.X * TileMap.TileSize + (TileMap.TileSize - body.Width) / 2;
        body.BoxTop = (tile.Y + 1) * TileMap.TileSize - body.Height;
        body.Subpixel.X = 0;
        body.Subpixel.Y = 0;
        body.Velocity.X = 0;
        body.Velocity.Y = 0;
        body.Collision.IsGrounded = false;
    }
}
