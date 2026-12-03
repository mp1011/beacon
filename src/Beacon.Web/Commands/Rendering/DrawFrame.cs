using Beacon.Core.Models.Actors;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

public sealed class DrawFrame(Player player)
{
    public void Execute()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawRectangle((int)MathF.Round(player.X), (int)MathF.Round(player.Y), player.Width, player.Height, Color.RayWhite);
        Raylib.EndDrawing();
    }
}
