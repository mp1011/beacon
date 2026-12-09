namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the orc's sprite, then the player's, then the hitbox view if on. Needs an active camera.</summary>
public sealed class DrawActors(DrawOrcSprite drawOrcSprite, DrawPlayerSprite drawPlayerSprite, DrawHitboxView drawHitboxView)
{
    public void Execute()
    {
        drawOrcSprite.Execute();
        drawPlayerSprite.Execute();
        drawHitboxView.Execute();
    }
}
