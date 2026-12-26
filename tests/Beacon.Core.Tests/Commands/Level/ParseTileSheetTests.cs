namespace Beacon.Core.Tests.Commands.Level;

public class ParseTileSheetTests
{
    private readonly TileMap _map = new();

    private void Parse(string json) =>
        new ParseTileSheet(_map).Execute(name: "tiles", image: "tiles.pixels.png", json);

    [Fact]
    public void ReadsAPlatform()
    {
        Parse("""{ "AA": {"tags": [], "type": "platform"} }""");

        Assert.Equal(expected: TileType.Platform, actual: _map.Sheets["tiles"].Types[1]);
    }

    [Theory]
    [InlineData("background", TileType.Background)]
    [InlineData("window", TileType.Window)]
    [InlineData("water", TileType.Water)]
    public void ReadsTheNewTileTypes(string name, TileType expected)
    {
        Parse($$"""{ "AA": {"type": "{{name}}"} }""");

        Assert.Equal(expected, actual: _map.Sheets["tiles"].Types[1]);
    }

    [Fact]
    public void NumbersCellsRowMajorFromOneAndReadsTheirTypes()
    {
        Parse("""
            {
              "AA": {"tags": [], "type": "solid"},
              "AB": {"tags": [], "type": "empty"},
              "BA": {"tags": [], "type": "solid"},
              "BB": {"tags": [], "type": "solid"}
            }
            """);

        var sheet = _map.Sheets["tiles"];
        Assert.Equal(expected: 2, actual: sheet.Columns);
        Assert.Equal(expected: "tiles.pixels.png", actual: sheet.Image);
        Assert.Equal(expected: TileType.Solid, actual: sheet.Types[1]);
        Assert.Equal(expected: TileType.Empty, actual: sheet.Types[2]);
        Assert.Equal(expected: [1, 2, 3, 4], actual: sheet.Types.Keys.Order());
    }

    [Fact]
    public void TheShippedSheetMakesTheWallTileSolid()
    {
        Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "tiles.pixels.json")));

        Assert.Equal(expected: TileType.Solid, actual: _map.Sheets["tiles"].Types[TileSheet.WallTile]);
    }

    /// <summary>A solid 3x2 sheet where the named cells also hold the given fields.</summary>
    private IReadOnlyDictionary<int, AutoTileRegion> AutoTilesOf(params (string Cell, string Fields)[] extra)
    {
        var cells = new[] { "AA", "AB", "AC", "BA", "BB", "BC" }.Select(cell =>
        {
            var fields = extra.Where(entry => entry.Cell == cell).Select(entry => ", " + entry.Fields);
            return $$"""  "{{cell}}": {"type": "solid"{{string.Concat(fields)}}}""";
        });
        Parse("{" + string.Join(separator: ",", values: cells) + "}");
        return _map.Sheets["tiles"].AutoTiles;
    }

    [Fact]
    public void EveryTileOfAnAutoRegionMapsToIt()
    {
        var tiles = AutoTilesOf(("AB", """ "auto_tiles_x": 2, "auto_tiles_y": 2 """));

        Assert.Equal(expected: [2, 3, 5, 6], actual: tiles.Keys.Order());
        Assert.All(
            collection: tiles.Values,
            action: region => Assert.Equal(
                expected: new AutoTileRegion(Column: 1, Row: 0, TilesX: 2, TilesY: 2),
                actual: region
            )
        );
    }

    [Theory]
    [InlineData(""" "auto_tiles_x": 2 """)]
    [InlineData(""" "auto_tiles_y": 2 """)]
    [InlineData(""" "auto_tiles_x": 0, "auto_tiles_y": 1 """)]
    [InlineData(""" "auto_tiles_x": -1, "auto_tiles_y": 1 """)]
    [InlineData(""" "auto_tiles_x": "2", "auto_tiles_y": 1 """)]
    [InlineData(""" "auto_tiles_x": 4, "auto_tiles_y": 1 """)]
    [InlineData(""" "auto_tiles_x": 1, "auto_tiles_y": 3 """)]
    [InlineData(""" "auto_tiles_x": 2147483647, "auto_tiles_y": 2147483647 """)]
    public void SkipsAnAutoRegionThatIsNotARectangleOfTheSheet(string fields) =>
        Assert.Empty(AutoTilesOf(("AA", fields)));

    [Fact]
    public void SkipsAnAutoRegionWithACellTheSheetDoesNotDescribe()
    {
        Parse("""
            {
              "AA": {"type": "solid", "auto_tiles_x": 2, "auto_tiles_y": 2},
              "AB": {"type": "solid"},
              "BB": {"type": "solid"}
            }
            """);

        Assert.Empty(_map.Sheets["tiles"].AutoTiles);
    }

    [Fact]
    public void OfTwoOverlappingAutoRegionsTheFirstCounts()
    {
        var tiles = AutoTilesOf(
            ("AB", """ "auto_tiles_x": 2, "auto_tiles_y": 1 """),
            ("AA", """ "auto_tiles_x": 2, "auto_tiles_y": 1 """)
        );

        Assert.Equal(expected: [1, 2], actual: tiles.Keys.Order());
    }

    [Theory]
    [InlineData("slant_floor", TileType.SlantFloor)]
    [InlineData("slant_ceiling", TileType.SlantCeiling)]
    [InlineData("slant_floor_platform", TileType.SlantFloorPlatform)]
    public void ReadsTheLineOfASlantedTile(string name, TileType type)
    {
        Parse($$"""{"AA": {"type": "solid"}, "AB": {"type": "{{name}}", "left_y": 0.25, "right_y": 1} }""");

        var expected = new TileShape(type, new Slant(LeftY: 0.25, RightY: 1));
        Assert.Equal(expected, actual: _map.Sheets["tiles"].ShapeOf(2));
    }

    [Theory]
    [InlineData("""{"A": {"type": "solid"}}""")]
    [InlineData("""{"aa": {"type": "solid"}}""")]
    [InlineData("""{"AA": {"type": "slope"}}""")]
    [InlineData("""{"AA": {"type": "slant_floor", "left_y": 0.5}}""")]
    [InlineData("""{"AA": {"type": "slant_floor", "left_y": 0.5, "right_y": 1.5}}""")]
    [InlineData("""{"AA": {"type": "slant_ceiling", "left_y": -0.1, "right_y": 1}}""")]
    [InlineData("""{"AA": {"type": "slant_floor_platform", "left_y": "0", "right_y": 1}}""")]
    public void RejectsABadKeyTypeOrSlant(string json) => Assert.Throws<FormatException>(() => Parse(json));
}
