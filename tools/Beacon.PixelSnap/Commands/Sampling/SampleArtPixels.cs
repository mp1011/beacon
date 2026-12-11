namespace Beacon.PixelSnap.Commands.Sampling;

/// <summary>One output pixel per grid cell whose center lies in the source, read as <see cref="SampleCells"/> does.</summary>
public sealed class SampleArtPixels(SampleCells sampleCells)
{
    public RgbaImage Execute(RgbaImage source, PixelGrid grid, byte alphaThreshold)
    {
        var (firstColumn, columns) = Cells(length: source.Width, grid.PixelSize, grid.OffsetX);
        var (firstRow, rows) = Cells(length: source.Height, grid.PixelSize, grid.OffsetY);
        var cells = new CellGrid(
            Left: grid.OffsetX + firstColumn * grid.PixelSize,
            Top: grid.OffsetY + firstRow * grid.PixelSize,
            CellWidth: grid.PixelSize,
            CellHeight: grid.PixelSize,
            columns,
            rows
        );
        return sampleCells.Execute(source, grid: cells, alphaThreshold);
    }

    /// <summary>The first cell index whose center is at or after 0, and how many centers fall before the length.</summary>
    private static (int First, int Count) Cells(int length, double size, double offset)
    {
        var first = (int)Math.Ceiling(-offset / size - 0.5);
        var last = (int)Math.Ceiling((length - offset) / size - 0.5) - 1;
        return (first, last - first + 1);
    }
}
