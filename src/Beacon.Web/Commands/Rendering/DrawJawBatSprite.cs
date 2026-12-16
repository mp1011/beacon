namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws a JawBat's current animation frame 1:1, mirrored while it faces left. Needs an active camera.</summary>
public sealed class DrawJawBatSprite(DrawSpriteFrame drawSpriteFrame)
{
    public void Execute(JawBat jawBat)
    {
        var sprite = jawBat.Sprite;
        var frames = sprite.Frames;
        if (frames.Count == 0 || sprite.SheetOf(sprite.Animation) is not { } sheet)
        {
            return;
        }

        var frame = frames[sprite.Frame];
        drawSpriteFrame.Execute(
            body: jawBat,
            sheet,
            frame,
            mirrored: jawBat.FacingLeft,
            flashStrength: sprite.HurtFlashStrength,
            flashHue: sprite.HurtFlashHue
        );
    }
}
