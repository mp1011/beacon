namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class FindInsertArea
{
    /// <summary>Destination rectangle in tile coordinates for artwork placed at the selection, or null if nothing is selected or it does not fit.</summary>
    public Rectangle? Execute(TilesetSheet sheet, Size artworkPixels)
    {
        if (sheet.Selected is not { } cell) return null;
        if (artworkPixels.Width < 1 || artworkPixels.Height < 1) return null;
        var area = new Rectangle(
            x: cell.X,
            y: cell.Y,
            width: (artworkPixels.Width + TilesetSheet.CellSize - 1) / TilesetSheet.CellSize,
            height: (artworkPixels.Height + TilesetSheet.CellSize - 1) / TilesetSheet.CellSize
        );
        return area.Right <= sheet.TilesX && area.Bottom <= sheet.TilesY ? area : null;
    }
}
