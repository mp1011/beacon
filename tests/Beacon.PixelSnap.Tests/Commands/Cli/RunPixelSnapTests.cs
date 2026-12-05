namespace Beacon.PixelSnap.Tests.Commands.Cli;

/// <summary>End to end through the real container, over files in a temp directory.</summary>
public class RunPixelSnapTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("pixelsnap-").FullName;
    private readonly ServiceProvider _provider = new ServiceCollection().AddPixelSnap().BuildServiceProvider();
    private readonly RgbaImage _art = SyntheticArt.Art(20, 16);

    public void Dispose()
    {
        _provider.Dispose();
        Directory.Delete(_directory, recursive: true);
    }

    private string WriteSource(double pixelSize)
    {
        var path = Path.Combine(_directory, "sprite.png");
        new SaveRgbaImage().Execute(SyntheticArt.Upscale(_art, pixelSize), path);
        return path;
    }

    private (int Code, string Output, string Error) Run(PixelSnapOptions options)
    {
        var (output, error) = (new StringWriter(), new StringWriter());
        var code = _provider.GetRequiredService<RunPixelSnap>().Execute(options, output, error);
        return (code, output.ToString(), error.ToString());
    }

    [Fact]
    public void Writes_the_art_at_one_pixel_per_art_pixel_and_reports_the_grid()
    {
        var source = WriteSource(7.5);

        var (code, output, _) = Run(new PixelSnapOptions(source));

        Assert.Equal(0, code);
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.pixels.png"));
        Assert.Equal(_art.Width, written.Width);
        Assert.Equal(_art.Height, written.Height);
        Assert.Equal(_art.Pixels.Count(p => p.A != 0), written.Pixels.Count(p => p.A != 0));
        Assert.Contains("sprite.pixels.png", output);
        Assert.Contains("pixel size 7.5", output);
        Assert.False(File.Exists(Path.Combine(_directory, "sprite.grid.png")));
    }

    [Fact]
    public void Debug_also_writes_the_grid_overlay_at_source_size()
    {
        var source = WriteSource(8);

        var (code, output, _) = Run(new PixelSnapOptions(source) { Debug = true });

        Assert.Equal(0, code);
        var overlay = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.grid.png"));
        Assert.Equal(160, overlay.Width);
        Assert.Contains("sprite.grid.png", output);
    }

    [Fact]
    public void A_second_run_writes_the_same_bytes()
    {
        var source = WriteSource(6.5);
        var output = Path.Combine(_directory, "sprite.pixels.png");

        Run(new PixelSnapOptions(source));
        var first = File.ReadAllBytes(output);
        Run(new PixelSnapOptions(source));

        Assert.Equal(first, File.ReadAllBytes(output));
    }

    [Fact]
    public void Given_size_and_colors_are_used()
    {
        var source = WriteSource(8);

        var (code, output, _) = Run(new PixelSnapOptions(source) { PixelSize = 4, Colors = 2 });

        Assert.Equal(0, code);
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.pixels.png"));
        Assert.Equal(40, written.Width);
        Assert.InRange(SyntheticArt.DistinctOpaqueColors(written), 1, 2);
        Assert.Contains("pixel size 4", output);
    }

    [Fact]
    public void A_missing_image_returns_1_with_a_message()
    {
        var (code, _, error) = Run(new PixelSnapOptions(Path.Combine(_directory, "missing.png")));

        Assert.Equal(1, code);
        Assert.Contains("missing.png", error);
    }
}
