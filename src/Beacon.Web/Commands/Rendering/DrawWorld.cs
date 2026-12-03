using System.Numerics;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.View;
using Beacon.Web.Models.Rendering;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world, as the camera sees it, to the virtual screen.</summary>
public sealed class DrawWorld(
    TileMap tileMap,
    Player player,
    Camera camera,
    VirtualScreen virtualScreen)
{
    public void Execute()
    {
        Raylib.BeginTextureMode(virtualScreen.Target);
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginMode2D(new Camera2D(Vector2.Zero, new Vector2(camera.X, camera.Y), 0f, 1f));

        foreach (var (tile, type) in tileMap.Tiles)
        {
            if (type == TileType.Solid)
            {
                Raylib.DrawRectangle(tile.X * TileMap.TileSize, tile.Y * TileMap.TileSize, TileMap.TileSize, TileMap.TileSize, Color.Gray);
            }
        }

        Raylib.DrawRectangle(player.X, player.Y, player.Width, player.Height, Color.RayWhite);
        Raylib.EndMode2D();
        Raylib.EndTextureMode();
    }
}
