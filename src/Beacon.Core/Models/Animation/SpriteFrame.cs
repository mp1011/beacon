namespace Beacon.Core.Models.Animation;

/// <summary>
/// One frame of a sprite sheet, in source image pixels. <see cref="Region"/> is relative to the image's top-left;
/// <see cref="Hitbox"/> and <see cref="Origin"/> are relative to the region's top-left. The origin is one point fixed
/// across all frames (the bottom-middle of the frame) and is drawn at the actor's <c>Position</c>.
/// </summary>
public sealed record SpriteFrame(PixelRect Region, PixelRect Hitbox, PixelPoint Origin);
