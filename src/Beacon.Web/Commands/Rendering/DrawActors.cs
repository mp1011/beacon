namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the actors' sprites in the order of <see cref="ListActorsBackToFront"/>, then the hitbox view if on. Needs an
/// active camera.
/// </summary>
public sealed class DrawActors(
    ListActorsBackToFront listActorsBackToFront,
    DrawOrcSprite drawOrcSprite,
    DrawPlayerSprite drawPlayerSprite,
    DrawHitboxView drawHitboxView)
{
    public void Execute()
    {
        foreach (var actor in listActorsBackToFront.Execute())
        {
            if (actor is Orc)
            {
                drawOrcSprite.Execute();
            }
            else
            {
                drawPlayerSprite.Execute();
            }
        }

        drawHitboxView.Execute();
    }
}
