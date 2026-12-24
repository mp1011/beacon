namespace Beacon.TileMaker.Commands.Drawing;

public sealed class OpenTile(FindTileGroup findTileGroup, ExtractTiles extractTiles, CollectPalette collectPalette)
{
    /// <summary>
    /// Copies the selected tile, or its whole auto region, for editing, and selects the upper left cell of what was copied so that
    /// inserting puts it back in place. Null, with the selection as it was, if nothing is selected or there is nothing drawn there.
    /// </summary>
    public TileCanvas? Execute(TilesetSheet sheet)
    {
        if (sheet.Selected is not { } cell) return null;
        var group = findTileGroup.Execute(sheet, cell);
        Select(sheet, cell: group.Location);
        if (extractTiles.Execute(sheet, tilesX: group.Width, tilesY: group.Height) is not { } image) return null;
        var palette = collectPalette.Execute(image);
        var source = new TileSource(sheet, Cells: group);
        if (palette.Any(color => color.A != 0)) return new TileCanvas(image, palette, source);
        image.Dispose();
        Select(sheet, cell);
        return null;
    }

    private static void Select(TilesetSheet sheet, Point cell) =>
        sheet.SelectAt(pixelX: cell.X * TilesetSheet.CellSize, pixelY: cell.Y * TilesetSheet.CellSize);
}
