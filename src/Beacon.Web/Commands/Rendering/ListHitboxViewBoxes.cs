namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The boxes the hitbox view shows, in world pixels, with their translucent colours: none while it is off; otherwise the
/// player's body box in magenta, then the orc's, the JawBat's and the Scittertooth's and each fireball's, then for each of them the shown frame's damage hitbox in red and
/// weakspot hitbox in green, if it has them.
/// </summary>
[ExceedsDependencyLimit("It lists the boxes of every actor, and each actor and the sprite are separate models.")]
public sealed class ListHitboxViewBoxes(
    DiagnosticsState diagnostics,
    Player player,
    EnemyRoster roster,
    ActorSprite sprite,
    PlaceFrameHitbox placeFrameHitbox)
{
    private static readonly Color BodyColor = new(r: 255, g: 0, b: 255, a: 96);
    private static readonly Color DamageColor = new(r: 255, g: 0, b: 0, a: 96);
    private static readonly Color WeakspotColor = new(r: 0, g: 255, b: 0, a: 96);

    public IReadOnlyList<(PixelRect Box, Color Color)> Execute()
    {
        if (!diagnostics.ShowHitboxes)
        {
            return [];
        }

        var boxes = new List<(PixelRect, Color)>
        {
            (new PixelRect(X: player.BoxLeft, Y: player.BoxTop, player.Width, player.Height), BodyColor),
        };
        foreach (var orc in roster.Orcs)
        {
            boxes.Add((new PixelRect(X: orc.BoxLeft, Y: orc.BoxTop, orc.Width, orc.Height), BodyColor));
        }

        foreach (var jawBat in roster.JawBats)
        {
            boxes.Add((new PixelRect(X: jawBat.BoxLeft, Y: jawBat.BoxTop, jawBat.Width, jawBat.Height), BodyColor));
        }

        foreach (var scittertooth in roster.Scittertooths)
        {
            var body = new PixelRect(
                X: scittertooth.BoxLeft,
                Y: scittertooth.BoxTop,
                scittertooth.Width,
                scittertooth.Height
            );
            boxes.Add((body, BodyColor));
        }

        foreach (var projectile in roster.Projectiles)
        {
            boxes.Add((
                new PixelRect(X: projectile.BoxLeft, Y: projectile.BoxTop, projectile.Width, projectile.Height),
                BodyColor
            ));
        }

        var frames = sprite.Frames;
        if (frames.Count > 0)
        {
            AddFrameBoxes(
                boxes,
                body: player,
                frames[sprite.Frame],
                mirrored: sprite.MirrorOverride ?? player.FacingLeft
            );
        }

        foreach (var orc in roster.Orcs)
        {
            var orcSprite = orc.Sprite;
            var orcFrames = orcSprite.Frames;
            if (orcSprite.Frame < orcFrames.Count)
            {
                AddFrameBoxes(
                    boxes,
                    body: orc,
                    orcFrames[orcSprite.Frame],
                    mirrored: orcSprite.MirrorOverride ?? orc.FacingLeft
                );
            }
        }

        foreach (var jawBat in roster.JawBats)
        {
            var jawBatSprite = jawBat.Sprite;
            var jawBatFrames = jawBatSprite.Frames;
            if (jawBatSprite.Frame < jawBatFrames.Count)
            {
                AddFrameBoxes(
                    boxes,
                    body: jawBat,
                    jawBatFrames[jawBatSprite.Frame],
                    mirrored: jawBatSprite.MirrorOverride ?? jawBat.FacingLeft
                );
            }
        }

        foreach (var scittertooth in roster.Scittertooths)
        {
            var scittertoothSprite = scittertooth.Sprite;
            var scittertoothFrames = scittertoothSprite.Frames;
            if (scittertoothSprite.Frame < scittertoothFrames.Count)
            {
                AddFrameBoxes(
                    boxes,
                    body: scittertooth,
                    scittertoothFrames[scittertoothSprite.Frame],
                    mirrored: scittertoothSprite.MirrorOverride ?? scittertooth.FacingLeft
                );
            }
        }

        return boxes;
    }

    private void AddFrameBoxes(List<(PixelRect, Color)> boxes, IBounded body, SpriteFrame frame, bool mirrored)
    {
        if (placeFrameHitbox.Execute(body, frame, hitbox: frame.DamageHitbox, mirrored) is { } damage)
        {
            boxes.Add((damage, DamageColor));
        }

        if (placeFrameHitbox.Execute(body, frame, hitbox: frame.WeakspotHitbox, mirrored) is { } weakspot)
        {
            boxes.Add((weakspot, WeakspotColor));
        }
    }
}
