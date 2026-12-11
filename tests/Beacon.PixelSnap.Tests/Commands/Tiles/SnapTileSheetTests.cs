namespace Beacon.PixelSnap.Tests.Commands.Tiles;

public class SnapTileSheetTests : IDisposable
{
    private readonly ServiceProvider _provider = new ServiceCollection().AddPixelSnap().BuildServiceProvider();

    public void Dispose() => _provider.Dispose();

    private TileSheetSnap Snap(RgbaImage source, PixelSnapOptions options) =>
        _provider.GetRequiredService<SnapTileSheet>().Execute(source, options);

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    public void Every_tile_is_recovered_without_separator_color(int separator)
    {
        var tiles = Enumerable.Range(start: 0, count: 6).Select(i => SyntheticArt.Tile(size: 16, seed: i + 1)).ToList();
        var source = SyntheticArt.Sheet(
            tiles: tiles,
            widths: [150.4, 153.7, 152.2],
            heights: [152.6, 151.3],
            separator
        );

        var snap = Snap(source, new PixelSnapOptions("") { Tiles = new TileCount(Columns: 3, Rows: 2) });

        var art = snap.Result!.ArtPixels;
        Assert.Equal(expected: 48, actual: art.Width);
        Assert.Equal(expected: 32, actual: art.Height);
        for (var y = 0; y < art.Height; y++)
        {
            for (var x = 0; x < art.Width; x++)
            {
                var (want, got) = (tiles[y / 16 * 3 + x / 16][x % 16, y % 16], art[x, y]);
                Assert.Equal(expected: 255, actual: got.A);
                Assert.InRange(actual: got.R, low: want.R - 5, high: want.R + 5);
                Assert.InRange(actual: got.G, low: want.G - 5, high: want.G + 5);
                Assert.InRange(actual: got.B, low: want.B - 5, high: want.B + 5);
            }
        }

        Assert.Equal(expected: SyntheticArt.Palette.Length, actual: snap.Result.PaletteSize);
    }

    [Fact]
    public void Near_identical_colors_in_two_tiles_share_one_palette_entry()
    {
        var left = new RgbaImage(width: 4, height: 4);
        var right = new RgbaImage(width: 4, height: 4);
        Array.Fill(array: left.Pixels, value: new Rgba(R: 100, G: 150, B: 200, A: 255));
        Array.Fill(array: right.Pixels, value: new Rgba(R: 103, G: 151, B: 198, A: 255));
        var source = SyntheticArt.Sheet(tiles: [left, right], widths: [40, 40], heights: [40], noise: 0);

        var snap = Snap(
            source,
            new PixelSnapOptions("") { Tiles = new TileCount(Columns: 2, Rows: 1), TileSize = 4 }
        );

        Assert.Equal(expected: 8, actual: snap.Result!.ArtPixels.Width);
        Assert.Equal(expected: 1, actual: SyntheticArt.DistinctOpaqueColors(snap.Result.ArtPixels));
    }

    [Fact]
    public void Tiles_smaller_than_the_tile_size_are_an_error()
    {
        var snap = Snap(
            source: new RgbaImage(width: 20, height: 20),
            new PixelSnapOptions("") { Tiles = new TileCount(Columns: 2, Rows: 2) }
        );

        Assert.Null(snap.Result);
        Assert.Contains(expectedSubstring: "--tile-size", actualString: snap.Error);
    }
}
