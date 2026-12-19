namespace Beacon.Core.Commands.View;

/// <summary>
/// The pieces of a layer's tiles that the camera sees, row by row. The layer scrolls by its parallax factor times the
/// camera's distance from the layer's anchor tile (the world's origin unless it has one), rounded down to a whole pixel,
/// so it sits that much short of (or past) its place on the Main Layer.
/// Each tile is cut at the Main Layer's tile borders, because the light of the Main Layer tile behind a pixel shades it.
/// </summary>
public sealed class PlaceLayerTiles(TileMap tileMap, Camera camera)
{
    private const int Size = TileMap.TileSize;

    public IReadOnlyList<LayerPiece> Execute(TileLayer layer)
    {
        var sheetNames = layer.SheetNames;
        var (shiftX, firstColumn, lastColumn) = Axis(
            camera: camera.Position.X,
            parallax: layer.ParallaxX,
            origin: layer.Origin.X,
            anchor: layer.Anchor.X,
            worldSize: layer.WorldWidth,
            viewSize: Camera.ViewWidth
        );
        var (shiftY, firstRow, lastRow) = Axis(
            camera: camera.Position.Y,
            parallax: layer.ParallaxY,
            origin: layer.Origin.Y,
            anchor: layer.Anchor.Y,
            worldSize: layer.WorldHeight,
            viewSize: Camera.ViewHeight
        );
        var pieces = new List<LayerPiece>();

        for (var row = firstRow; row <= lastRow; row++)
        {
            for (var column = firstColumn; column <= lastColumn; column++)
            {
                var number = layer.Tiles[column % layer.Width, row % layer.Height];
                if (number != 0)
                {
                    var sheetName = sheetNames[TileId.Slot(number)];
                    Cut(
                        pieces,
                        layer,
                        sheetName,
                        source: tileMap.Sheets[sheetName].SourceRegion(TileId.Cell(number)),
                        left: (layer.Origin.X + column) * Size + shiftX,
                        top: (layer.Origin.Y + row) * Size + shiftY
                    );
                }
            }
        }

        return pieces;
    }

    /// <summary>
    /// One axis of a layer: how far it is shifted from its place on the Main Layer, and the first and last of its tiles
    /// (counted from the origin) in view. The last is before the first when the view misses the layer.
    /// </summary>
    private static (int Shift, int First, int Last) Axis(int camera, double parallax, int origin, int anchor, int worldSize, int viewSize)
    {
        var anchorPixel = anchor * Size;
        var scrolled = anchorPixel + (int)Math.Floor((camera - anchorPixel) * parallax);
        var viewStart = scrolled - origin * Size;
        return (
            Shift: camera - scrolled,
            First: Math.Max(0, TileAt(viewStart)),
            Last: Math.Min(worldSize - 1, TileAt(viewStart + viewSize - 1))
        );
    }

    /// <summary>Adds the parts of one layer tile, at (left, top) in the world, that lie on each Main Layer tile.</summary>
    private static void Cut(List<LayerPiece> pieces, TileLayer layer, string sheetName, PixelRect source, int left, int top)
    {
        for (var y = TileAt(top); y <= TileAt(top + Size - 1); y++)
        {
            var pieceTop = Math.Max(top, y * Size);
            var height = Math.Min(top + Size, (y + 1) * Size) - pieceTop;

            for (var x = TileAt(left); x <= TileAt(left + Size - 1); x++)
            {
                var pieceLeft = Math.Max(left, x * Size);
                var width = Math.Min(left + Size, (x + 1) * Size) - pieceLeft;
                if (IsMasked(layer, x: x, y: y))
                {
                    continue;
                }

                pieces.Add(new LayerPiece(
                    Source: new PixelRect(X: source.X + pieceLeft - left, Y: source.Y + pieceTop - top, width, height),
                    Destination: new PixelRect(X: pieceLeft, Y: pieceTop, width, height),
                    LightTile: new TileCoordinate(x, y),
                    Sheet: sheetName
                ));
            }
        }
    }

    /// <summary>
    /// Whether the layer's mask hides the tiles over a Main Layer tile. A layer with a mask hides every tile outside the
    /// mask's extent too; one without a mask hides nothing.
    /// </summary>
    private static bool IsMasked(TileLayer layer, int x, int y)
    {
        if (layer.Mask is not { } mask)
        {
            return false;
        }

        var column = x - layer.Anchor.X;
        var row = y - layer.Anchor.Y;
        return column < 0 || column >= mask.GetLength(0)
            || row < 0 || row >= mask.GetLength(1)
            || mask[column, row];
    }

    /// <summary>The tile holding a pixel, rounding down for negative pixels too.</summary>
    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)Size);
}
