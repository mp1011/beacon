namespace Beacon.PixelSnap.Tests.Commands.Cli;

/// <summary>End to end through the real container, over files in a temp directory.</summary>
public class RunPixelSnapTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("pixelsnap-").FullName;
    private readonly ServiceProvider _provider = new ServiceCollection().AddPixelSnap().BuildServiceProvider();
    private readonly RgbaImage _art = SyntheticArt.Art(width: 20, height: 16);

    public void Dispose()
    {
        _provider.Dispose();
        Directory.Delete(path: _directory, recursive: true);
    }

    private string WriteSource(double pixelSize)
    {
        var path = Path.Combine(_directory, "sprite.png");
        new SaveRgbaImage().Execute(image: SyntheticArt.Upscale(_art, pixelSize), path);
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

        Assert.Equal(expected: 0, actual: code);
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.pixels.png"));
        Assert.Equal(expected: _art.Width, actual: written.Width);
        Assert.Equal(expected: _art.Height, actual: written.Height);
        Assert.Equal(expected: _art.Pixels.Count(p => p.A != 0), actual: written.Pixels.Count(p => p.A != 0));
        Assert.Contains(expectedSubstring: "sprite.pixels.png", actualString: output);
        Assert.Contains(expectedSubstring: "pixel size 7.5", actualString: output);
        Assert.False(File.Exists(Path.Combine(_directory, "sprite.grid.png")));
    }

    [Fact]
    public void Debug_also_writes_the_grid_overlay_at_source_size()
    {
        var source = WriteSource(8);

        var (code, output, _) = Run(new PixelSnapOptions(source) { Debug = true });

        Assert.Equal(expected: 0, actual: code);
        var overlay = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.grid.png"));
        Assert.Equal(expected: 160, actual: overlay.Width);
        Assert.Contains(expectedSubstring: "sprite.grid.png", actualString: output);
    }

    [Fact]
    public void A_second_run_writes_the_same_bytes()
    {
        var source = WriteSource(6.5);
        var output = Path.Combine(_directory, "sprite.pixels.png");

        Run(new PixelSnapOptions(source));
        var first = File.ReadAllBytes(output);
        Run(new PixelSnapOptions(source));

        Assert.Equal(expected: first, actual: File.ReadAllBytes(output));
    }

    [Fact]
    public void Given_size_and_colors_are_used()
    {
        var source = WriteSource(8);

        var (code, output, _) = Run(new PixelSnapOptions(source) { PixelSize = 4, Colors = 2 });

        Assert.Equal(expected: 0, actual: code);
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "sprite.pixels.png"));
        Assert.Equal(expected: 40, actual: written.Width);
        Assert.InRange(actual: SyntheticArt.DistinctOpaqueColors(written), low: 1, high: 2);
        Assert.Contains(expectedSubstring: "pixel size 4", actualString: output);
    }

    private string WriteSheet()
    {
        var path = Path.Combine(_directory, "sheet.png");
        var tiles = Enumerable.Range(start: 0, count: 4).Select(i => SyntheticArt.Tile(size: 8, seed: i + 1)).ToList();
        new SaveRgbaImage().Execute(image: SyntheticArt.Sheet(tiles, widths: [66, 65], heights: [64, 67]), path);
        return path;
    }

    [Fact]
    public void Tile_sheet_mode_writes_a_gapless_sheet_and_lists_the_interiors()
    {
        var options = new PixelSnapOptions(WriteSheet()) { Tiles = new TileCount(Columns: 2, Rows: 2), TileSize = 8 };

        var (code, output, _) = Run(options with { Debug = true });

        Assert.Equal(expected: 0, actual: code);
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "sheet.pixels.png"));
        Assert.Equal(expected: 16, actual: written.Width);
        Assert.Equal(expected: 16, actual: written.Height);
        Assert.Contains(expectedSubstring: "sheet.pixels.png", actualString: output);
        Assert.Contains(expectedSubstring: "Palette: 5 colors", actualString: output);
        Assert.Matches(expectedRegexPattern: @"\(1,1\) \d+,\d+ \d+x\d+", actualString: output);
        Assert.Contains(expectedSubstring: "sheet.grid.png", actualString: output);

        var overlay = new LoadRgbaImage().Execute(Path.Combine(_directory, "sheet.grid.png"));
        Assert.Equal(expected: 143, actual: overlay.Width);
        // The interior's outline, then a line between its art pixels.
        var start = Enumerable.Range(start: 0, count: 20).Select(x => overlay[x, 20]).ToList();
        Assert.Contains(expected: DrawTileOverlay.InteriorColor, collection: start);
        Assert.Contains(expected: DrawGridOverlay.LineColor, collection: start);
    }

    [Fact]
    public void A_layout_that_is_not_in_the_sheet_returns_1_and_writes_nothing()
    {
        var (code, _, error) = Run(new PixelSnapOptions(WriteSheet()) { Tiles = new TileCount(Columns: 3, Rows: 3) });

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "3x3", actualString: error);
        Assert.False(File.Exists(Path.Combine(_directory, "sheet.pixels.png")));
    }

    private static readonly PixelRegion StandingFrame = new(X: 0, Y: 0, Width: 16, Height: 30);
    private static readonly PixelRegion CrouchingFrame = new(X: 16, Y: 0, Width: 16, Height: 30);

    /// <summary>A sheet with a standing and a crouching frame, and a source image of a new crouch on a finer grid.</summary>
    private (string Source, string Sheet) WriteCharacter()
    {
        var sheet = new RgbaImage(width: 32, height: 30);
        Paste(sheet, frame: SyntheticArt.Art(width: 16, height: 30, seed: 1), region: StandingFrame);
        Paste(sheet, frame: SyntheticArt.Art(width: 16, height: 22, seed: 2), region: CrouchingFrame);
        var sheetPath = Path.Combine(_directory, "hero.pixels.png");
        new SaveRgbaImage().Execute(image: sheet, path: sheetPath);

        var source = Path.Combine(_directory, "slash.png");
        var crouch = SyntheticArt.Art(width: 40, height: 46, seed: 3);
        new SaveRgbaImage().Execute(image: SyntheticArt.Upscale(art: crouch, pixelSize: 5), path: source);
        return (source, sheetPath);
    }

    private static void Paste(RgbaImage sheet, RgbaImage frame, PixelRegion region)
    {
        for (var y = 0; y < frame.Height; y++)
        {
            for (var x = 0; x < frame.Width; x++)
            {
                sheet[region.X + x, region.Y + y] = frame[x, y];
            }
        }
    }

    private int WrittenSpriteHeight()
    {
        var written = new LoadRgbaImage().Execute(Path.Combine(_directory, "slash.pixels.png"));
        return Enumerable.Range(start: 0, count: written.Height)
            .Count(y => Enumerable.Range(start: 0, count: written.Width).Any(x => written[x, y].A != 0));
    }

    [Fact]
    public void Matching_draws_the_sprite_as_tall_as_the_frame_with_the_same_pose()
    {
        var (source, sheet) = WriteCharacter();

        Run(new PixelSnapOptions(source));
        var unmatched = WrittenSpriteHeight();
        var (code, output, _) = Run(
            new PixelSnapOptions(source) { Match = new SizeReference(Path: sheet, Region: CrouchingFrame) });

        // The border around the art is transparent, so a sprite is 2 shorter than its frame.
        Assert.Equal(expected: 44, actual: unmatched);
        Assert.Equal(expected: 0, actual: code);
        Assert.Equal(expected: 20, actual: WrittenSpriteHeight());
        Assert.Contains(expectedSubstring: "16,0,16,30", actualString: output);
    }

    [Fact]
    public void A_missing_sheet_to_match_returns_1_and_writes_nothing()
    {
        var gone = Path.Combine(_directory, "gone.png");

        AssertNotMatched(match: new SizeReference(Path: gone, Region: CrouchingFrame), because: "gone.png");
    }

    [Fact]
    public void A_match_region_outside_the_sheet_returns_1_and_writes_nothing() => AssertNotMatched(
        match: new SizeReference(
            Path: WriteCharacter().Sheet,
            Region: new PixelRegion(X: 0, Y: 0, Width: 500, Height: 8)
        ),
        because: "0,0,500,8"
    );

    [Fact]
    public void An_empty_match_region_returns_1_and_writes_nothing() => AssertNotMatched(
        match: new SizeReference(
            Path: WriteCharacter().Sheet,
            Region: new PixelRegion(X: 17, Y: 23, Width: 8, Height: 6)
        ),
        because: "empty"
    );

    private void AssertNotMatched(SizeReference match, string because)
    {
        var (source, _) = WriteCharacter();

        var (code, _, error) = Run(new PixelSnapOptions(source) { Match = match });

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: because, actualString: error);
        Assert.False(File.Exists(Path.Combine(_directory, "slash.pixels.png")));
    }

    [Fact]
    public void A_missing_image_returns_1_with_a_message()
    {
        var (code, _, error) = Run(new PixelSnapOptions(Path.Combine(_directory, "missing.png")));

        Assert.Equal(expected: 1, actual: code);
        Assert.Contains(expectedSubstring: "missing.png", actualString: error);
    }
}
