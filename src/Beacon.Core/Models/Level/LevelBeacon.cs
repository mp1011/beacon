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

    private PixelRect Box => Sprite.BodyBox(facingLeft: false, fallback: default);

    public int Width => Box.Width;

    public int Height => Box.Height;

    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);
}
