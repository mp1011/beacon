namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Draws every tile of a tile set, laid out as in its sheet, and outlines the selected tile if it is of this set.
/// </summary>
public sealed class DrawTilePalette(WorldImages images)
{
    /// <summary>A tile's width and height in the palette, in screen pixels.</summary>
    public const int CellSize = 32;

    public static readonly Color SelectionColor = Color.FromArgb(alpha: 255, red: 255, green: 200, blue: 0);

    public void Execute(Graphics graphics, EditorState state, string set = TileSheet.DefaultName)
    {
        if (state.TileSheetOf(set) is not { } sheet || images.TileSetImage(set) is not { } art)
        {
            return;
        }

        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        foreach (var id in sheet.Types.Keys)
        {
            var source = sheet.SourceRegion(id);
            graphics.DrawImage(
                image: art,
                destRect: Cell(sheet, id),
                srcRect: new Rectangle(source.X, source.Y, source.Width, source.Height),
                srcUnit: GraphicsUnit.Pixel
            );
        }

        if (state.TileSetNames.IndexOf(set) == TileId.Slot(state.SelectedTile)
            && sheet.Types.ContainsKey(TileId.Cell(state.SelectedTile)))
        {
            // Inside the cell, so that the grid's own edge cannot clip it.
            var outline = Cell(sheet, id: TileId.Cell(state.SelectedTile));
            outline.Inflate(width: -2, height: -2);
            graphics.PixelOffsetMode = PixelOffsetMode.Default;
            using var pen = new Pen(SelectionColor, width: 4);
            graphics.DrawRectangle(pen, rect: outline);
        }
    }

    private static Rectangle Cell(TileSheet sheet, int id) => new(
        x: (id - 1) % sheet.Columns * CellSize,
        y: (id - 1) / sheet.Columns * CellSize,
        width: CellSize,
        height: CellSize
    );
}
