using System.Numerics;
using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.View;
using Beacon.Web.Models.Rendering;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world to the virtual screen, then scales that to the window with letterboxing.</summary>
public sealed class DrawFrame(
    TileMap tileMap,
    Player player,
    Camera camera,
    VirtualScreen virtualScreen,
    FitViewToWindow fitViewToWindow)
{
    public void Execute()
    {
        DrawWorld();
        DrawToWindow();
    }

    private void DrawWorld()
    {
        Raylib.BeginTextureMode(virtualScreen.Target);
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginMode2D(new Camera2D(Vector2.Zero, new Vector2(camera.PixelX, camera.PixelY), 0f, 1f));

        foreach (var (tile, type) in tileMap.Tiles)
        {
            if (type == TileType.Solid)
            {
                Raylib.DrawRectangle(tile.X * TileMap.TileSize, tile.Y * TileMap.TileSize, TileMap.TileSize, TileMap.TileSize, Color.Gray);
            }
        }

        Raylib.EndMode2D();

        // Drawn in view space: see Camera.ScreenX.
        Raylib.DrawRectangle(camera.ScreenX(player.X), camera.ScreenY(player.Y), player.Width, player.Height, Color.RayWhite);
        Raylib.EndTextureMode();
    }

    private void DrawToWindow()
    {
        var placement = fitViewToWindow.Execute(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        // Render textures are stored bottom-up, hence the negative source height.
        Raylib.DrawTexturePro(
            virtualScreen.Target.Texture,
            new Rectangle(0, 0, Camera.ViewWidth, -Camera.ViewHeight),
            new Rectangle(placement.OffsetX, placement.OffsetY, Camera.ViewWidth * placement.Scale, Camera.ViewHeight * placement.Scale),
            Vector2.Zero,
            0f,
            Color.White);
        Raylib.EndDrawing();
    }
}
