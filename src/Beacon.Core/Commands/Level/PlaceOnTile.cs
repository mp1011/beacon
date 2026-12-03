using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>Places a body at rest on a tile: centred, feet on the tile's bottom edge.</summary>
public sealed class PlaceOnTile
{
    public void Execute(ICollidable body, TileCoordinate tile)
    {
        body.X = tile.X * TileMap.TileSize + (TileMap.TileSize - body.Width) / 2;
        body.Y = (tile.Y + 1) * TileMap.TileSize - body.Height;
        body.SubpixelX = 0;
        body.SubpixelY = 0;
        body.VelocityX = 0;
        body.VelocityY = 0;
    }
}
