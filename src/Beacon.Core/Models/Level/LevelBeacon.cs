namespace Beacon.Core.Models.Level;

/// <summary>
/// A Beacon in the level, drawn from two sprites: a crystal over its base. <see cref="Position"/> is the base's foot in
/// world pixels, set by <see cref="Commands.Level.PlaceBeaconsOnTiles"/>; the box is the one around both parts' hitboxes.
/// An active Beacon's crystal glows and emits light, an inactive one's is dull and dark. It is not an actor: it neither
/// moves nor collides.
/// </summary>
public sealed class LevelBeacon : IBounded, IMultiPart
{
    /// <summary>From the centre of the Beacon's tile, where the light starts, to <see cref="Position"/>.</summary>
    public static readonly PixelPoint FootFromTileCentre = new(X: 1, Y: 86);

    /// <summary>Where the crystal stands relative to the base's foot: in the base's setting.</summary>
    private static readonly PixelPoint CrystalOffset = new(X: -1, Y: -48);

    public LevelBeacon(TileCoordinate tile, bool active)
    {
        Tile = tile;
        Active = active;
        Parts = [Base, Crystal];
    }

    /// <summary>The tile the Beacon's light starts from, which is empty. It is at the crystal.</summary>
    public TileCoordinate Tile { get; }

    /// <summary>Whether the Beacon is lit: its crystal is animated and its light is traced.</summary>
    public bool Active { get; set; }

    public IntVector Position { get; } = new();

    public SpritePart Base { get; } = new(BeaconAnimations.Base);

    public SpritePart Crystal { get; } = new(BeaconAnimations.Crystal, CrystalOffset);

    public IReadOnlyList<SpritePart> Parts { get; }

    private PixelRect Box => this.PartsBox;

    public int Width => Box.Width;

    public int Height => Box.Height;

    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);
}
