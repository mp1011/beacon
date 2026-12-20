namespace Beacon.TileMaker.Commands.Generation;

[ExceedsDependencyLimit("the pipeline is load, sample, palette, save and size check, each its own Command")]
public sealed class SnapMegatile(LoadRgbaImage load, SampleCells sample, ApplyPalette palette, SaveRgbaImage save, CheckMegatileSize check)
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
        check.Execute(actual: image.Size, expected);
        return new Bitmap(image);
    }
}
