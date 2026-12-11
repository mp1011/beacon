namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where a frame's secondary hitbox is in the world for a body, or null if the frame has none. It is placed and mirrored as <see cref="PlaceSpriteFrame"/> draws the art, so it stays on the pixels it was marked on.
/// </summary>
public sealed class PlaceSecondaryHitbox(PlaceSpriteFrame placeSpriteFrame)
{
    public PixelRect? Execute(IBounded body, SpriteFrame frame, bool mirrored = false)
    {
        if (frame.SecondaryHitbox is not { } box)
        {
            return null;
        }

        var art = placeSpriteFrame.Execute(body, frame, mirrored);
        return new PixelRect(
            X: art.X + (mirrored ? art.Width - box.X - box.Width : box.X),
            Y: art.Y + box.Y,
            box.Width,
            box.Height
        );
    }
}
