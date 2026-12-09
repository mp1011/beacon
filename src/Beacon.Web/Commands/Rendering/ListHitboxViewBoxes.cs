namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The boxes the hitbox view shows, in world pixels, with their translucent colours: none while it is off; otherwise the
/// player's body box in magenta, then the shown frame's secondary hitbox, if it has one, in red.
/// </summary>
public sealed class ListHitboxViewBoxes(DiagnosticsState diagnostics, Player player, ActorSprite sprite, PlaceSecondaryHitbox placeSecondaryHitbox)
{
    private static readonly Color BodyColor = new(255, 0, 255, 96);
    private static readonly Color SecondaryColor = new(255, 0, 0, 96);

    public IReadOnlyList<(PixelRect Box, Color Color)> Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return [];
        }

        var boxes = new List<(PixelRect, Color)> { (new PixelRect(player.BoxLeft, player.BoxTop, player.Width, player.Height), BodyColor) };
        var frames = sprite.Frames;
        if (frames.Count > 0 && placeSecondaryHitbox.Execute(player, frames[sprite.Frame], sprite.MirrorOverride ?? player.FacingLeft) is { } secondary)
        {
            boxes.Add((secondary, SecondaryColor));
        }

        return boxes;
    }
}
