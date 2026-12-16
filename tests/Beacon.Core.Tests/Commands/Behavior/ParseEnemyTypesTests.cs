namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseEnemyTypesTests
{
    private readonly EnemyTypeRegistry _registry = new();

    private void Parse(string json) => new ParseEnemyTypes(_registry).Execute(json);

    private static string Entry(string name, string kind = "orc", string marker = "X", string colour = "112233") =>
        $$"""{ "name": "{{name}}", "kind": "{{kind}}", "stats": "s.json", "sheet": "h.json", "image": "i.png", "marker": "{{marker}}", "colour": "{{colour}}" }""";

    private static string Types(params string[] entries)
    {
        var joined = string.Join(separator: ",", values: entries);
        return $$"""{ "types": [ {{joined}} ] }""";
    }

    private string ParseError(params string[] entries) =>
        Assert.Throws<FormatException>(() => Parse(Types(entries))).Message;

    [Fact]
    public void ReadsEachTypeWithItsKindFilesAndMarkers()
    {
        Parse(TestEnemyTypes.Json);

        Assert.Equal(expected: ["orc", "jawbat"], actual: _registry.Types.Select(type => type.Name));
        var orc = Assert.IsType<EnemyTypeDefinition>(_registry.FindByMarker('N'));
        Assert.Equal(expected: ("orc", "o.json", "o.png"), actual: (orc.Kind, orc.StatsFile, orc.ImageFile));
        Assert.Equal(expected: 0x000080, actual: orc.Colour);
        Assert.Equal(expected: "jawbat", actual: _registry.FindByColour(0x008080)?.Name);
        Assert.Null(_registry.FindByMarker('Z'));
    }

    [Fact]
    public void TwoTypesOfOneKindCanCoexist()
    {
        Parse(Types(Entry(name: "orc", marker: "N", colour: "000080"), Entry(name: "brute", marker: "X")));

        Assert.Equal(expected: ["orc", "brute"], actual: _registry.Types.Select(type => type.Name));
        Assert.All(collection: _registry.Types, action: type => Assert.Equal(expected: "orc", actual: type.Kind));
    }

    [Fact]
    public void ADuplicateMarkerNamesTheEntry()
    {
        var error = ParseError(Entry(name: "a"), Entry(name: "b", colour: "445566"));

        Assert.Contains(expectedSubstring: "'b'", actualString: error);
    }

    [Fact]
    public void ADuplicateColourNamesTheEntry()
    {
        var error = ParseError(Entry(name: "a"), Entry(name: "b", marker: "Y"));

        Assert.Contains(expectedSubstring: "'b'", actualString: error);
    }

    [Theory]
    [InlineData("P")]
    [InlineData("#")]
    [InlineData(".")]
    [InlineData("B")]
    [InlineData("b")]
    public void AReservedMarkerNamesTheEntry(string marker)
    {
        var error = ParseError(Entry(name: "brute", marker: marker));

        Assert.Contains(expectedSubstring: "'brute'", actualString: error);
    }

    [Theory]
    [InlineData("800000")]
    [InlineData("000000")]
    [InlineData("008000")]
    [InlineData("808000")]
    [InlineData("404000")]
    public void AReservedColourNamesTheEntry(string colour)
    {
        var error = ParseError(Entry(name: "brute", colour: colour));

        Assert.Contains(expectedSubstring: "'brute'", actualString: error);
    }

    [Fact]
    public void AnUnknownKindNamesTheEntry()
    {
        var error = ParseError(Entry(name: "ghost", kind: "wraith"));

        Assert.Contains(expectedSubstring: "'ghost'", actualString: error);
    }

    [Fact]
    public void ARepeatedNameNamesTheEntry()
    {
        var error = ParseError(Entry(name: "a"), Entry(name: "a", marker: "Y", colour: "445566"));

        Assert.Contains(expectedSubstring: "'a'", actualString: error);
    }
}
