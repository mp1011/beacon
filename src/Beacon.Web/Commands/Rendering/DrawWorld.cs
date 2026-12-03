using System.Numerics;
using Beacon.Core.Models.View;
using Beacon.Web.Models.Rendering;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world, as the camera sees it, to the virtual screen.</summary>
public sealed class DrawWorld(
    DrawTiles drawTiles,
    DrawActors drawActors,
    Camera camera,
    VirtualScreen virtualScreen)
{
    public void Execute()
    {
        Raylib.BeginTextureMode(virtualScreen.Target);
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginMode2D(new Camera2D(Vector2.Zero, new Vector2(camera.Position.X, camera.Position.Y), 0f, 1f));

        drawTiles.Execute();
        drawActors.Execute();
        Raylib.EndMode2D();
        Raylib.EndTextureMode();
    }
}
