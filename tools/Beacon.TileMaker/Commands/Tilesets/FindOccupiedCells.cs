namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class FindOccupiedCells(FindInsertArea findInsertArea)
{
    /// <summary>Cells in the destination that already hold pixels or metadata.</summary>
    public IReadOnlyList<Point> Execute(TilesetSheet sheet, Bitmap artwork)
    {
        if (findInsertArea.Execute(sheet, artworkPixels: artwork.Size) is not { } area) return [];
        var occupied = new List<Point>();
        for (var y = area.Top; y < area.Bottom; y++)
            for (var x = area.Left; x < area.Right; x++)
            {
                var hasMetadata = sheet.Metadata.ContainsKey(TilesetSheet.TileKey(x: x, y: y));
                var hasPixels = HasPixels(sheet.Image, cellX: x, cellY: y);
                if (hasMetadata || hasPixels) occupied.Add(new Point(x: x, y: y));
            }
        return occupied;
    }

    private static bool HasPixels(Bitmap image, int cellX, int cellY)
    {
        for (var y = cellY * TilesetSheet.CellSize; y < (cellY + 1) * TilesetSheet.CellSize; y++)
            for (var x = cellX * TilesetSheet.CellSize; x < (cellX + 1) * TilesetSheet.CellSize; x++)
                if (image.GetPixel(x, y).A != 0) return true;
        return false;
    }
}
