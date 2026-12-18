namespace Beacon.TileMaker;

public sealed class SnapMegatile(LoadRgbaImage load, SampleCells sample, ApplyPalette palette, SaveRgbaImage save)
{
    public Bitmap Execute(string sourcePath, Size expected)
    {
        var source = load.Execute(sourcePath);
        var grid = new CellGrid(
            Left: 0,
            Top: 0,
            CellWidth: source.Width / (double)expected.Width,
            CellHeight: source.Height / (double)expected.Height,
            Columns: expected.Width,
            Rows: expected.Height
        );
        var pixels = sample.Execute(source, grid, PixelSnapOptions.DefaultAlphaThreshold);
        var snapped = palette.Execute(image: pixels, colors: null, PixelSnapOptions.DefaultTolerance);
        var path = Path.ChangeExtension(sourcePath, extension: ".pixels.png");
        save.Execute(snapped.Image, path);
        using var image = new Bitmap(path);
        Validate(actual: image.Size, expected);
        return new Bitmap(image);
    }

    public static void Validate(Size actual, Size expected)
    {
        if (actual != expected)
            throw new InvalidDataException($"Expected {expected.Width}×{expected.Height}, received {actual.Width}×{actual.Height}.");
    }
}
