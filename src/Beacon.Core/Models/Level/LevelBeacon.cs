namespace Beacon.Core.Models.Level;

/// <summary>
/// A Beacon in the level as a sprite in the world. <see cref="Position"/> is its sprite frame's origin (the centre of
/// the crystal) in world pixels, set by <see cref="Commands.Level.PlaceBeaconsOnTiles"/>; the box is the shown frame's
/// hitbox. An active Beacon glows and emits light, an inactive one is dull and dark. It is not an actor: it neither
/// moves nor collides.
/// </summary>
public sealed class LevelBeacon(TileCoordinate tile, bool active) : IBounded
{
    /// <summary>The tile the Beacon stands on, which is empty.</summary>
    public TileCoordinate Tile { get; } = tile;

    /// <summary>Whether the Beacon is lit: it plays <see cref="BeaconAnimations.Glowing"/> and its light is traced.</summary>
    public bool Active { get; set; } = active;

    public IntVector Position { get; } = new();

    public ActorSprite Sprite { get; } = new();

    public int Width => ShownFrame?.Hitbox.Width ?? 0;

    public int Height => ShownFrame?.Hitbox.Height ?? 0;

    public PixelPoint BoxOffset => ShownFrame is { } frame
        ? new PixelPoint(X: frame.Hitbox.X - frame.Origin.X, Y: frame.Hitbox.Y - frame.Origin.Y)
        : default;

    private SpriteFrame? ShownFrame => Sprite.Frame < Sprite.Frames.Count ? Sprite.Frames[Sprite.Frame] : null;
}
