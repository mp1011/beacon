namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws a Scittertooth's current animation frame 1:1, mirrored while it faces left. Needs an active camera.</summary>
public sealed class DrawScittertoothSprite(DrawSpriteFrame drawSpriteFrame)
{
    public void Execute(Scittertooth scittertooth)
    {
        var sprite = scittertooth.Sprite;
        var frames = sprite.Frames;
        if (frames.Count == 0 || sprite.SheetOf(sprite.Animation) is not { } sheet)
        {
            return;
        }

        var frame = frames[sprite.Frame];
        drawSpriteFrame.Execute(
            body: scittertooth,
            sheet,
            frame,
            mirrored: scittertooth.FacingLeft,
            flashStrength: sprite.HurtFlashStrength,
            flashHue: sprite.HurtFlashHue
        );
    }
}
