namespace Beacon.PixelSnap.Tests.Commands.Tiles;

public class FindTileInteriorsTests
{
    private readonly FindTileInteriors _sut = new(new MeasureSeparatorLines());

    private static readonly double[] Widths = [150.4, 153.7, 152.2];
    private static readonly double[] Heights = [152.6, 151.3];

    private static List<RgbaImage> Tiles(int count) =>
        Enumerable.Range(start: 0, count).Select(i => SyntheticArt.Tile(size: 16, seed: i + 1)).ToList();

    /// <summary>Gives every tile a dark row and column, so they cross the whole sheet.</summary>
    private static List<RgbaImage> TilesWithDarkLines()
    {
        var tiles = Tiles(6);
        foreach (var tile in tiles)
        {
            for (var i = 0; i < 16; i++)
            {
                tile[i, 5] = SyntheticArt.Separator;
                tile[11, i] = SyntheticArt.Separator;
            }
        }

        return tiles;
    }

    private static void AssertInteriors(TileLayout layout, int separator)
    {
        Assert.Null(layout.Error);
        Assert.Equal(expected: 6, actual: layout.Interiors!.Count);
        foreach (var interior in layout.Interiors)
        {
            var left = separator * (interior.Column + 1) + Widths.Take(interior.Column).Sum();
            var top = separator * (interior.Row + 1) + Heights.Take(interior.Row).Sum();
            Assert.InRange(actual: interior.Left, low: left - 3, high: left + 3);
            Assert.InRange(actual: interior.Top, low: top - 3, high: top + 3);
            Assert.InRange(actual: interior.Width, low: Widths[interior.Column] - 4, high: Widths[interior.Column] + 4);
            Assert.InRange(actual: interior.Height, low: Heights[interior.Row] - 4, high: Heights[interior.Row] + 4);
        }
    }

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    public void Finds_every_interior_row_by_row(int separator)
    {
        var sheet = SyntheticArt.Sheet(Tiles(6), Widths, Heights, separator);

        var layout = _sut.Execute(image: sheet, tiles: new TileCount(Columns: 3, Rows: 2));

        AssertInteriors(layout, separator);
        Assert.Equal(
            expected: [(0, 0), (1, 0), (2, 0), (0, 1), (1, 1), (2, 1)],
            actual: layout.Interiors!.Select(i => (i.Column, i.Row))
        );
    }

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    public void Dark_tile_art_is_not_taken_for_a_separator(int separator)
    {
        var sheet = SyntheticArt.Sheet(TilesWithDarkLines(), Widths, Heights, separator);

        AssertInteriors(layout: _sut.Execute(image: sheet, tiles: new TileCount(Columns: 3, Rows: 2)), separator);
    }

    [Theory]
    [InlineData(6, 2)]
    [InlineData(3, 4)]
    [InlineData(2, 2)]
    [InlineData(4, 2)]
    [InlineData(1, 2)]
    public void Separators_that_disagree_with_the_layout_are_an_error(int columns, int rows)
    {
        var sheet = SyntheticArt.Sheet(Tiles(6), Widths, Heights);

        var layout = _sut.Execute(image: sheet, tiles: new TileCount(columns, rows));

        Assert.Null(layout.Interiors);
        Assert.Contains(expectedSubstring: $"{columns}x{rows}", actualString: layout.Error);
    }

    [Fact]
    public void Tiles_smaller_than_a_source_pixel_are_an_error()
    {
        var layout = _sut.Execute(new RgbaImage(width: 4, height: 4), tiles: new TileCount(Columns: 8, Rows: 1));

        Assert.Null(layout.Interiors);
        Assert.NotNull(layout.Error);
    }
}
