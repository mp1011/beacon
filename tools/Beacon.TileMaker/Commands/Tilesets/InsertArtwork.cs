namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class InsertArtwork(FindInsertArea findInsertArea)
{
    /// <summary>Copies the artwork's native pixels at the selected cell. Returns false (sheet untouched) if it does not fit.</summary>
    public bool Execute(TilesetSheet sheet, Bitmap artwork)
    {
        if (findInsertArea.Execute(sheet, artworkPixels: artwork.Size) is not { } area) return false;
        using var g = Graphics.FromImage(sheet.Image);
        g.CompositingMode = CompositingMode.SourceCopy;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        // Clear whole destination cells first so partial artwork leaves no stale pixels.
        var origin = new Point(x: area.X * TilesetSheet.CellSize, y: area.Y * TilesetSheet.CellSize);
        var cellsSize = new Size(
            width: area.Width * TilesetSheet.CellSize,
            height: area.Height * TilesetSheet.CellSize
        );
        var cells = new Rectangle(location: origin, size: cellsSize);
        g.FillRectangle(Brushes.Transparent, rect: cells);
        g.DrawImage(
            image: artwork,
            destRect: new Rectangle(location: origin, size: artwork.Size),
            srcRect: new Rectangle(location: Point.Empty, size: artwork.Size),
            srcUnit: GraphicsUnit.Pixel
        );
        return true;
    }
}
