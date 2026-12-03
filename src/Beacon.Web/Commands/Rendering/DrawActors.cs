using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Raylib_cs;

namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws each actor as a placeholder rectangle, the player on top. Needs an active camera.</summary>
public sealed class DrawActors(Player player, DummyTestNPC npc)
{
    public void Execute()
    {
        Draw(npc, Color.Orange);
        Draw(player, Color.RayWhite);
    }

    private static void Draw(IBounded actor, Color color) =>
        Raylib.DrawRectangle(actor.Position.X, actor.Position.Y, actor.Width, actor.Height, color);
}
