namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class ExtractTiles(FindInsertArea findInsertArea)
{
    /// <summary>Copies the pixels of a tilesX × tilesY block starting at the selected cell; null if nothing is selected or the block does not fit.</summary>
    public Bitmap? Execute(TilesetSheet sheet, int tilesX, int tilesY)
    {
        var wanted = new Size(width: tilesX * TilesetSheet.CellSize, height: tilesY * TilesetSheet.CellSize);
        if (findInsertArea.Execute(sheet, artworkPixels: wanted) is not { } area) return null;
        var block = new Rectangle(
            x: area.X * TilesetSheet.CellSize,
            y: area.Y * TilesetSheet.CellSize,
            width: area.Width * TilesetSheet.CellSize,
            height: area.Height * TilesetSheet.CellSize
        );
        return sheet.Image.Clone(rect: block, format: PixelFormat.Format32bppArgb);
    }
}
