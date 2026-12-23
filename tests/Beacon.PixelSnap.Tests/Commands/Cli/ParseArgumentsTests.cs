namespace Beacon.PixelSnap.Tests.Commands.Cli;

public class ParseArgumentsTests
{
    private readonly ParseArguments _sut = new();

    [Fact]
    public void A_path_alone_gets_the_defaults()
    {
        var parsed = _sut.Execute(["hero.png"]);

        Assert.Null(parsed.Error);
        Assert.Equal(expected: new PixelSnapOptions("hero.png"), actual: parsed.Options);
    }

    [Fact]
    public void Reads_every_option()
    {
        var parsed = _sut.Execute(
            ["--pixel-size", "7.5", "hero.png", "--offset", "1.5,3", "--colors", "12", "--tolerance", "4.5", "--alpha-threshold", "64", "--debug"]);

        Assert.Equal(
            expected: new PixelSnapOptions("hero.png")
            {
                PixelSize = 7.5,
                OffsetX = 1.5,
                OffsetY = 3,
                Colors = 12,
                Tolerance = 4.5,
                AlphaThreshold = 64,
                Debug = true,
            },
            actual: parsed.Options
        );
    }

    [Fact]
    public void Reads_the_tile_sheet_options()
    {
        var parsed = _sut.Execute(["sheet.png", "--tiles", "8x4", "--tile-size", "32"]);

        Assert.Equal(
            expected: new PixelSnapOptions("sheet.png") { Tiles = new TileCount(Columns: 8, Rows: 4), TileSize = 32 },
            actual: parsed.Options
        );
    }

    [Fact]
    public void Reads_the_size_matching_options()
    {
        var parsed = _sut.Execute(["slash.png", "--match", "hero.pixels.png", "--match-region", "2,11,28,20"]);

        Assert.Equal(
            expected: new PixelSnapOptions("slash.png")
            {
                Match = new SizeReference(
                    Path: "hero.pixels.png",
                    Region: new PixelRegion(X: 2, Y: 11, Width: 28, Height: 20)
                ),
            },
            actual: parsed.Options
        );
    }

    [Theory]
    [InlineData("auto", null)]
    [InlineData("0", 0)]
    public void Colors_accepts_auto_and_zero(string value, int? expected)
    {
        Assert.Equal(expected, actual: _sut.Execute(["hero.png", "--colors", value]).Options!.Colors);
    }

    [Fact]
    public void Help_gives_neither_options_nor_an_error()
    {
        var parsed = _sut.Execute(["--help"]);

        Assert.Null(parsed.Options);
        Assert.Null(parsed.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a.png b.png")]
    [InlineData("hero.png --bogus")]
    [InlineData("hero.png --pixel-size")]
    [InlineData("hero.png --pixel-size abc")]
    [InlineData("hero.png --pixel-size 1")]
    [InlineData("hero.png --offset 3")]
    [InlineData("hero.png --offset -1,2")]
    [InlineData("hero.png --colors -2")]
    [InlineData("hero.png --colors 300")]
    [InlineData("hero.png --tolerance -1")]
    [InlineData("hero.png --alpha-threshold 256")]
    [InlineData("hero.png --tiles 8")]
    [InlineData("hero.png --tiles 0x8")]
    [InlineData("hero.png --tiles 8x300")]
    [InlineData("hero.png --tiles 8x8 --tile-size 0")]
    [InlineData("hero.png --tile-size 16")]
    [InlineData("hero.png --tiles 8x8 --pixel-size 8")]
    [InlineData("hero.png --offset 1,1 --tiles 8x8")]
    [InlineData("hero.png --match")]
    [InlineData("hero.png --match idle.png")]
    [InlineData("hero.png --match idle.png --match-region 0,0,8,8 --pixel-size 8")]
    [InlineData("hero.png --match idle.png --match-region 0,0,8,8 --tiles 8x8")]
    [InlineData("hero.png --match-region 0,0,8,8")]
    [InlineData("hero.png --match idle.png --match-region 0,0,8")]
    [InlineData("hero.png --match idle.png --match-region 0,0,0,8")]
    [InlineData("hero.png --match idle.png --match-region -1,0,8,8")]
    public void Bad_arguments_give_an_error(string args)
    {
        var parsed = _sut.Execute(args.Split(separator: ' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Null(parsed.Options);
        Assert.False(string.IsNullOrWhiteSpace(parsed.Error));
    }
}
