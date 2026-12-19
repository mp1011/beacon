namespace Beacon.Core.Models.Level;

/// <summary>
/// Part of a layer tile to draw: <paramref name="Source"/> in the sheet image goes to <paramref name="Destination"/> in
/// world pixels, shaded by the light of <paramref name="LightTile"/>, the one Main Layer tile it covers. The image is the
/// one of the sheet named <paramref name="Sheet"/>.
/// </summary>
public readonly record struct LayerPiece(
    PixelRect Source,
    PixelRect Destination,
    TileCoordinate LightTile,
    string Sheet = TileSheet.DefaultName);
