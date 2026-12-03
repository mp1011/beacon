using System.Numerics;
using Beacon.Core.Commands.View;
using Beacon.Core.Models.View;
using Beacon.Web.Models.Rendering;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Scales the virtual screen to the window, letterboxed.</summary>
public sealed class DrawToWindow(VirtualScreen virtualScreen, FitViewToWindow fitViewToWindow)
{
    public void Execute()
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
