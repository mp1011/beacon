namespace Beacon.Core.Tests.Commands.Level;

public class ParseTileLayersTests
{
    private readonly TileMap _map = new TileMap().WithSheet();

    private void Parse(params string[] layers) =>
        new ParseTileLayers(_map).Execute($$"""{ "layers": [{{string.Join(separator: ',', value: layers)}}] }""");

    private static string Layer(
        int order = -1,
        string tiles = "\"GA ..\"",
        int worldWidth = 8,
        int worldHeight = 4) =>
        $$"""
        {
            "order": {{order}}, "parallaxX": 0.25, "parallaxY": 0.5, "originX": -3, "originY": 7,
            "worldWidth": {{worldWidth}}, "worldHeight": {{worldHeight}}, "tiles": [{{tiles}}]
        }
        """;

    [Fact]
    public void ReadsALayersPlacementAndScrollSpeed()
    {
        Parse(Layer());

        var layer = Assert.Single(_map.Layers);
        Assert.Equal(expected: -1, actual: layer.Order);
        Assert.Equal(expected: (0.25, 0.5), actual: (layer.ParallaxX, layer.ParallaxY));
        Assert.Equal(expected: new TileCoordinate(X: -3, Y: 7), actual: layer.Origin);
        Assert.Equal(expected: (8, 4), actual: (layer.WorldWidth, layer.WorldHeight));
        Assert.Equal(expected: TileSheet.DefaultName, actual: layer.Sheet);
    }

    [Fact]
    public void ReadsRowsOfCellNamesAsTileIdsWithTwoDotsForEmpty()
    {
        Parse(Layer(tiles: "\"GD GF ..\", \"DG .. AA\""));

        var tiles = Assert.Single(_map.Layers).Tiles;
        Assert.Equal(expected: new[,] { { 52, 31 }, { 54, 0 }, { 0, 1 } }, actual: tiles);
    }

    [Fact]
    public void OrdersTheLayersBackToFrontAndReplacesTheOldOnes()
    {
        Parse(Layer(order: 5));

        Parse(Layer(order: 1), Layer(order: -2), Layer(order: -1));

        Assert.Equal(expected: [-2, -1, 1], actual: _map.Layers.Select(layer => layer.Order));
    }

    [Theory]
    [InlineData(0, "\"GA ..\"", 8, 4)] // the Main Layer's own order
    [InlineData(-1, "", 8, 4)] // no rows
    [InlineData(-1, "\"\"", 8, 4)] // an empty row
    [InlineData(-1, "\"GA ..\", \"GA\"", 8, 4)] // ragged rows
    [InlineData(-1, "\"G ..\"", 8, 4)] // not a cell name
    [InlineData(-1, "\"ZZ ..\"", 8, 4)] // not on the sheet
    [InlineData(-1, "\"AI ..\"", 8, 4)] // past the last column
    [InlineData(-1, "\"GA ..\"", 1, 4)] // world narrower than the tiles
    [InlineData(-1, "\"GA\", \"GA\"", 8, 1)] // world shorter than the tiles
    public void RejectsABadLayer(int order, string tiles, int worldWidth, int worldHeight) =>
        Assert.Throws<FormatException>(() => Parse(Layer(order, tiles, worldWidth, worldHeight)));
}
