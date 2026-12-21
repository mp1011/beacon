namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws a projectile's current animation frame 1:1, mirrored while it flies left. Needs an active camera.</summary>
public sealed class DrawProjectileSprite(DrawSpriteFrame drawSpriteFrame)
{
    public void Execute(Projectile projectile)
    {
        var sprite = projectile.Sprite;
        var frames = sprite.Frames;
        if (frames.Count == 0 || sprite.SheetOf(sprite.Animation) is not { } sheet)
        {
            return;
        }

        drawSpriteFrame.Execute(
            body: projectile,
            sheet,
            frames[sprite.Frame],
            mirrored: projectile.FacingLeft,
            flashStrength: 0f,
            flashHue: 0
        );
    }
}
