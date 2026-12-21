namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the actors' sprites in the order of <see cref="ListActorsBackToFront"/>, then the hitbox view if on. Needs an
/// active camera.
/// </summary>
[ExceedsDependencyLimit("The drawing order, one draw command per actor and the hitbox view on top.")]
public sealed class DrawActors(
    ListActorsBackToFront listActorsBackToFront,
    DrawOrcSprite drawOrcSprite,
    DrawJawBatSprite drawJawBatSprite,
    DrawScittertoothSprite drawScittertoothSprite,
    DrawProjectileSprite drawProjectileSprite,
    DrawPlayerSprite drawPlayerSprite,
    DrawHitboxView drawHitboxView)
{
    public void Execute()
    {
        foreach (var actor in listActorsBackToFront.Execute())
        {
            switch (actor)
            {
                case Orc orc:
                    drawOrcSprite.Execute(orc);
                    break;
                case JawBat jawBat:
                    drawJawBatSprite.Execute(jawBat);
                    break;
                case Scittertooth scittertooth:
                    drawScittertoothSprite.Execute(scittertooth);
                    break;
                case Projectile projectile:
                    drawProjectileSprite.Execute(projectile);
                    break;
                default:
                    drawPlayerSprite.Execute();
                    break;
            }
        }

        drawHitboxView.Execute();
    }
}
