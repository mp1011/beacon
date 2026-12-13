namespace Beacon.Core.Models.Animation;

/// <summary>
/// One frame of a sprite sheet, in source image pixels. <see cref="Region"/> is relative to the image's top-left;
/// <see cref="Hitbox"/> and <see cref="Origin"/> are relative to the region's top-left. The origin is drawn at the
/// actor's <c>Position</c>, so frames line up when their art sits at the same place relative to it.
/// </summary>
public sealed record SpriteFrame(PixelRect Region, PixelRect Hitbox, PixelPoint Origin, int? Duration = null)
{
    /// <summary>An optional box, relative to the region like <see cref="Hitbox"/>: where the frame does damage.</summary>
    public PixelRect? DamageHitbox { get; init; }

    /// <summary>An optional box, relative to the region like <see cref="Hitbox"/>: where the actor is vulnerable.</summary>
    public PixelRect? WeakspotHitbox { get; init; }

    /// <summary>The image area to draw from. A negative width draws it mirrored left to right.</summary>
    public PixelRect SourceRegion(bool mirrored) => mirrored ? Region with { Width = -Region.Width } : Region;
}
