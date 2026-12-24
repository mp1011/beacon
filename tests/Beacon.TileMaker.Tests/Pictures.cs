namespace Beacon.TileMaker.Tests;

/// <summary>Hand-built bitmaps and pixel comparisons for the drawing tests.</summary>
public static class Pictures
{
    public static Bitmap Blank(int width, int height) => new(width, height, PixelFormat.Format32bppArgb);

    public static void FillCell(TilesetSheet sheet, int x, int y, Color color)
    {
        using var g = Graphics.FromImage(sheet.Image);
        using var brush = new SolidBrush(color);
        g.FillRectangle(
            brush: brush,
            x: x * TilesetSheet.CellSize,
            y: y * TilesetSheet.CellSize,
            width: TilesetSheet.CellSize,
            height: TilesetSheet.CellSize
        );
    }

    public static void SelectCell(TilesetSheet sheet, int x, int y) =>
        sheet.SelectAt(pixelX: x * TilesetSheet.CellSize, pixelY: y * TilesetSheet.CellSize);

    /// <summary>The pixels of a color, row by row.</summary>
    public static IReadOnlyList<Point> PixelsOf(Bitmap image, Color color) =>
    [
        .. from y in Enumerable.Range(start: 0, count: image.Height)
           from x in Enumerable.Range(start: 0, count: image.Width)
           where image.GetPixel(x, y).ToArgb() == color.ToArgb()
           select new Point(x, y),
    ];

    public static IReadOnlyList<int> Argb(IEnumerable<Color> colors) => [.. colors.Select(color => color.ToArgb())];
}
