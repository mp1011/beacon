namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where one of a frame's optional hitboxes is in the world for a body, or null if the frame has none. It is placed and
/// mirrored as <see cref="PlaceSpriteFrame"/> draws the art, so it stays on the pixels it was marked on.
/// </summary>
public sealed class PlaceFrameHitbox(PlaceSpriteFrame placeSpriteFrame)
{
    /// <param name="hitbox">The frame's <see cref="SpriteFrame.DamageHitbox"/> or <see cref="SpriteFrame.WeakspotHitbox"/>.</param>
    public PixelRect? Execute(IBounded body, SpriteFrame frame, PixelRect? hitbox, bool mirrored = false)
    {
        if (hitbox is not { } box)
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
