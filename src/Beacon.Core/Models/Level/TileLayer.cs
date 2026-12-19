namespace Beacon.Core.Models.Level;

/// <summary>
/// A finite decorative layer behind (negative <see cref="Order"/>) or in front of (positive) the Main Layer.
/// <see cref="Tiles"/> holds tile ids (0 is empty) indexed <c>[x, y]</c> and repeats over the
/// <see cref="WorldWidth"/> by <see cref="WorldHeight"/> tiles from <see cref="Origin"/>.
/// The parallax factors are how far the layer scrolls for each pixel the camera moves; with the camera at (0,0) the
/// layer lines up with the Main Layer. A layer with an <see cref="Anchor" /> lines up when the camera is at that tile
/// instead. A <see cref="Mask"/>, indexed <c>[x, y]</c> from the Anchor over the Main Layer, hides the layer's pieces on
/// the Main Layer tiles it marks, and every Main Layer tile outside the mask's extent; it scrolls with the Main Layer, not
/// with the layer. A layer with no mask hides nothing.
/// </summary>
[ExceedsDependencyLimit("Plain data read from a layer file, not dependencies.")]
public sealed record TileLayer(
    int Order,
    double ParallaxX,
    double ParallaxY,
    TileCoordinate Origin,
    int WorldWidth,
    int WorldHeight,
    int[,] Tiles,
    string Sheet = TileSheet.DefaultName,
    TileCoordinate Anchor = default,
    bool[,]? Mask = null,
    IReadOnlyList<string>? Sheets = null)
{
    /// <summary>The names of the sheets the slots of the tile numbers pick (see <see cref="TileId"/>); just <see cref="Sheet"/> if not listed.</summary>
    public IReadOnlyList<string> SheetNames => Sheets ?? [Sheet];

    public int Width => Tiles.GetLength(0);

    public int Height => Tiles.GetLength(1);
}
