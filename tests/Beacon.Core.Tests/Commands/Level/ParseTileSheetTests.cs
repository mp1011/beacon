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

    [Fact]
    public void ReadsAutoTileRulesAsCellIds()
    {
        Parse("""
            {
              "AA": {"type": "solid", "auto_group": "grass", "auto_right": ["AB", "BB"], "auto_bottom": ["BA"]},
              "AB": {"type": "solid", "auto_group": "grass", "auto_left": ["AA"], "auto_top": ["BB"]},
              "BA": {"type": "solid"},
              "BB": {"type": "solid"}
            }
            """);

        var rules = _map.Sheets["tiles"].AutoTiles;
        Assert.Equal(expected: [1, 2], actual: rules.Keys.Order());
        Assert.Equal(expected: "grass", actual: rules[1].Group);
        Assert.Equal(expected: [2, 4], actual: rules[1].Right);
        Assert.Equal(expected: [3], actual: rules[1].Bottom);
        Assert.Empty(rules[1].Left);
        Assert.Empty(rules[1].Top);
        Assert.Equal(expected: [1], actual: rules[2].Left);
        Assert.Equal(expected: [4], actual: rules[2].Top);
    }

    [Fact]
    public void SkipsAutoTilesThatAreNotCellsOfTheSheet()
    {
        Parse("""{ "AA": {"type": "solid", "auto_group": "g", "auto_left": ["A", "ZZ", "AA"]} }""");

        Assert.Equal(expected: [1], actual: _map.Sheets["tiles"].AutoTiles[1].Left);
    }

    [Theory]
    [InlineData("""{"A": {"type": "solid"}}""")]
    [InlineData("""{"aa": {"type": "solid"}}""")]
    [InlineData("""{"AA": {"type": "slope"}}""")]
    public void RejectsABadKeyOrType(string json) => Assert.Throws<FormatException>(() => Parse(json));
}
