namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>One of the sprites a Beacon is drawn from: the frame shown and where its origin is from the centre of the Beacon's tile, in world pixels.</summary>
public sealed record BeaconArtPart(SpriteFrame Frame, PixelPoint FromTileCentre);
