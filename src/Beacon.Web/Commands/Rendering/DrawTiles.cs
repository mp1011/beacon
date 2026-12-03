using Beacon.Core.Models.Level;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the tile map in world coordinates. Needs an active camera.</summary>
public sealed class DrawTiles(TileMap tileMap)
{
    public void Execute()
    {
        foreach (var (tile, type) in tileMap.Tiles)
        {
            if (type == TileType.Solid)
            {
                Raylib.DrawRectangle(tile.X * TileMap.TileSize, tile.Y * TileMap.TileSize, TileMap.TileSize, TileMap.TileSize, Color.Gray);
            }
        }
    }
}
