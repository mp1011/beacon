namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws every Beacon's current animation frame 1:1, unshaded: a Beacon is a light. Needs an active camera.</summary>
public sealed class DrawBeacon(TileMap tileMap, DrawSpriteFrame drawSpriteFrame)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            var sprite = beacon.Sprite;
            if (sprite.Frame >= sprite.Frames.Count || sprite.SheetOf(sprite.Animation) is not { } sheet)
            {
                continue;
            }

            drawSpriteFrame.Execute(
                body: beacon,
                sheet,
                sprite.Frames[sprite.Frame],
                mirrored: false,
                flashStrength: 0f,
                flashHue: 0
            );
        }
    }
}
