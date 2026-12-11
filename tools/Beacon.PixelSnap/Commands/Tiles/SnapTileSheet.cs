namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>
/// Snaps each tile on its own grid, <c>TileSize</c> art pixels a side, assembles them without gaps, then reduces the
/// whole sheet to one palette.
/// </summary>
public sealed class SnapTileSheet(FindTileInteriors findTileInteriors, SampleCells sampleCells, ApplyPalette applyPalette)
{
    public TileSheetSnap Execute(RgbaImage source, PixelSnapOptions options)
    {
        var tiles = options.Tiles ?? throw new ArgumentException(
            message: "Tile sheet mode needs a layout.",
            paramName: nameof(options)
        );
        var layout = findTileInteriors.Execute(image: source, tiles);
        if (layout.Interiors is not { } interiors)
        {
            return new TileSheetSnap(Result: null, layout.Error);
        }

        var size = options.TileSize;
        if (interiors.Any(i => i.Width < size || i.Height < size))
        {
            return new TileSheetSnap(
                Result: null,
                Error: $"A {tiles.Columns}x{tiles.Rows} layout gives tiles under {size} source pixels; " +
                    "lower --tile-size."
            );
        }

        var sheet = new RgbaImage(width: tiles.Columns * size, height: tiles.Rows * size);
        foreach (var interior in interiors)
        {
            var grid = new CellGrid(
                interior.Left,
                interior.Top,
                CellWidth: interior.Width / size,
                CellHeight: interior.Height / size,
                Columns: size,
                Rows: size
            );
            var tile = sampleCells.Execute(source, grid, options.AlphaThreshold);
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    sheet[interior.Column * size + x, interior.Row * size + y] = tile[x, y];
                }
            }
        }

        var quantized = applyPalette.Execute(image: sheet, options.Colors, options.Tolerance);
        return new TileSheetSnap(
            new TileSheetResult(
                ArtPixels: quantized.Image,
                interiors,
                quantized.PaletteSize,
                PaletteError: quantized.Error
            ),
            Error: null
        );
    }
}
