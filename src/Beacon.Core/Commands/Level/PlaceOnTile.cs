using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>Places a body at rest on a tile: centred, feet on the tile's bottom edge.</summary>
public sealed class PlaceOnTile
{
    public void Execute(ICollidable body, TileCoordinate tile)
    {
        body.Position.X = tile.X * TileMap.TileSize + (TileMap.TileSize - body.Width) / 2;
        body.Position.Y = (tile.Y + 1) * TileMap.TileSize - body.Height;
        body.Subpixel.X = 0;
        body.Subpixel.Y = 0;
        body.Velocity.X = 0;
        body.Velocity.Y = 0;
    }
}
