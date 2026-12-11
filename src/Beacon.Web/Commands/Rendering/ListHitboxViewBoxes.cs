namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The boxes the hitbox view shows, in world pixels, with their translucent colours: none while it is off; otherwise the
/// player's body box in magenta, then the orc's, then the shown frame's secondary hitbox, if it has one, in red.
/// </summary>
[ExceedsDependencyLimit("It lists the boxes of every actor, and each actor and the sprite are separate models.")]
public sealed class ListHitboxViewBoxes(DiagnosticsState diagnostics, Player player, Orc orc, ActorSprite sprite, PlaceSecondaryHitbox placeSecondaryHitbox)
{
    private static readonly Color BodyColor = new(r: 255, g: 0, b: 255, a: 96);
    private static readonly Color SecondaryColor = new(r: 255, g: 0, b: 0, a: 96);

    public IReadOnlyList<(PixelRect Box, Color Color)> Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return [];
        }

        var boxes = new List<(PixelRect, Color)>
        {
            (new PixelRect(X: player.BoxLeft, Y: player.BoxTop, player.Width, player.Height), BodyColor),
            (new PixelRect(X: orc.BoxLeft, Y: orc.BoxTop, orc.Width, orc.Height), BodyColor),
        };
        var frames = sprite.Frames;
        if (frames.Count > 0 && placeSecondaryHitbox.Execute(
            body: player,
            frames[sprite.Frame],
            mirrored: sprite.MirrorOverride ?? player.FacingLeft
        ) is { } secondary)
        {
            boxes.Add((secondary, SecondaryColor));
        }

        var orcSprite = orc.Sprite;
        var orcFrames = orcSprite.Frames;
        if (orcSprite.Frame < orcFrames.Count
            && placeSecondaryHitbox.Execute(
                body: orc,
                orcFrames[orcSprite.Frame],
                mirrored: orcSprite.MirrorOverride ?? orc.FacingLeft
            ) is { } orcSecondary)
        {
            boxes.Add((orcSecondary, SecondaryColor));
        }

        return boxes;
    }
}
