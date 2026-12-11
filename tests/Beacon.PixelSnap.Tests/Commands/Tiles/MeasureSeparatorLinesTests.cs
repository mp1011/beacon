namespace Beacon.PixelSnap.Tests.Commands.Tiles;

public class MeasureSeparatorLinesTests
{
    private readonly MeasureSeparatorLines _sut = new();

    private static RgbaImage Image(Rgba color)
    {
        var image = new RgbaImage(width: 20, height: 10);
        Array.Fill(array: image.Pixels, value: color);
        return image;
    }

    private static void Column(RgbaImage image, int x, Rgba color)
    {
        for (var y = 0; y < image.Height; y++)
        {
            image[x, y] = color;
        }
    }

    [Fact]
    public void Adjacent_dark_lines_make_one_run()
    {
        var image = Image(SyntheticArt.Palette[2]);
        Column(image, x: 5, color: SyntheticArt.Separator);
        Column(image, x: 6, color: SyntheticArt.Separator);
        Column(image, x: 19, color: SyntheticArt.Separator);

        Assert.Equal(
            expected: [new SeparatorRun(Start: 5, End: 7), new SeparatorRun(Start: 19, End: 20)],
            actual: _sut.Execute(image, ProfileAxis.X)
        );
        Assert.Empty(_sut.Execute(image, ProfileAxis.Y));
    }

    [Fact]
    public void Light_lines_and_transparent_lines_are_not_separators()
    {
        var image = Image(SyntheticArt.Palette[2]);
        Column(image, x: 5, color: SyntheticArt.Palette[1]);
        Column(image, x: 9, color: Rgba.Transparent);

        Assert.Empty(_sut.Execute(image, ProfileAxis.X));
    }

    [Fact]
    public void A_line_that_is_dark_only_in_part_is_not_a_separator()
    {
        var image = Image(SyntheticArt.Palette[2]);
        for (var y = 0; y < 6; y++)
        {
            image[5, y] = SyntheticArt.Separator;
        }

        Assert.Empty(_sut.Execute(image, ProfileAxis.X));
    }
}
