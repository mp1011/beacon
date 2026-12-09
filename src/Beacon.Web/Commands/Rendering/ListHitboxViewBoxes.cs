namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The boxes the hitbox view shows, in world pixels, with their translucent colours: none while it is off; otherwise the
/// player's body box in magenta, then the orc's, then the shown frame's secondary hitbox, if it has one, in red.
/// </summary>
[ExceedsDependencyLimit("It lists the boxes of every actor, and each actor and the sprite are separate models.")]
public sealed class ListHitboxViewBoxes(DiagnosticsState diagnostics, Player player, Orc orc, ActorSprite sprite, PlaceSecondaryHitbox placeSecondaryHitbox)
{
    private static readonly Color BodyColor = new(255, 0, 255, 96);
    private static readonly Color SecondaryColor = new(255, 0, 0, 96);

    public IReadOnlyList<(PixelRect Box, Color Color)> Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return [];
        }

        var boxes = new List<(PixelRect, Color)>
        {
            (new PixelRect(player.BoxLeft, player.BoxTop, player.Width, player.Height), BodyColor),
            (new PixelRect(orc.BoxLeft, orc.BoxTop, orc.Width, orc.Height), BodyColor),
        };
        var frames = sprite.Frames;
        if (frames.Count > 0 && placeSecondaryHitbox.Execute(player, frames[sprite.Frame], sprite.MirrorOverride ?? player.FacingLeft) is { } secondary)
        {
            boxes.Add((secondary, SecondaryColor));
        }

        var orcSprite = orc.Sprite;
        var orcFrames = orcSprite.Frames;
        if (orcSprite.Frame < orcFrames.Count
            && placeSecondaryHitbox.Execute(orc, orcFrames[orcSprite.Frame], orcSprite.MirrorOverride ?? orc.FacingLeft) is { } orcSecondary)
        {
            boxes.Add((orcSecondary, SecondaryColor));
        }

        return boxes;
    }
}
