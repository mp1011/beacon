namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the shown frame of each part of a body built from several sprites, 1:1 and back to front. A part with no frame to
/// show is skipped. Needs an active camera.
/// </summary>
public sealed class DrawSpriteParts(DrawSpriteFrame drawSpriteFrame)
{
    public void Execute(IMultiPart body)
    {
        foreach (var part in body.Parts)
        {
            var sprite = part.Sprite;
            if (sprite.Frame >= sprite.Frames.Count || sprite.SheetOf(sprite.Animation) is not { } sheet)
            {
                continue;
            }

            drawSpriteFrame.Execute(
                body,
                sheet,
                sprite.Frames[sprite.Frame],
                mirrored: false,
                flashStrength: 0f,
                flashHue: 0,
                part.Offset
            );
        }
    }
}
