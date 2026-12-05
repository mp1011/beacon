namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the NPC as a placeholder rectangle, then the player's sprite, then the hitbox view if on. Needs an active camera.</summary>
public sealed class DrawActors(DummyTestNPC npc, DrawPlayerSprite drawPlayerSprite, DrawHitboxView drawHitboxView)
{
    public void Execute()
    {
        Raylib.DrawRectangle(npc.Position.X, npc.Position.Y, npc.Width, npc.Height, Color.Orange);
        drawPlayerSprite.Execute();
        drawHitboxView.Execute();
    }
}
