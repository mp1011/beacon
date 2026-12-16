namespace Beacon.Core.Tests.Commands.World;

public class ParseWorldRegionsTests
{
    private static List<WorldRegion> Parse(string json) =>
        new ParseWorldRegions(checkName: new CheckWorldRegionName(), checkPlacement: new CheckWorldRegionPlacement())
            .Execute(json);

    [Fact]
    public void ReadsTheRegionsInFileOrder()
    {
        var regions = Parse("""{ "regions": { "zeta": "5,-300,16,256", "alpha": "100,40,20,30" } }""");

        WorldRegion[] expected =
        [
            new(Name: "zeta", Bounds: new Rectangle(x: 5, y: -300, width: 16, height: 256)),
            new(Name: "alpha", Bounds: new Rectangle(x: 100, y: 40, width: 20, height: 30)),
        ];
        Assert.Equal(expected: expected, actual: regions);
    }

    [Theory]
    [InlineData("""{ "regions": { "a": "0,0,20,20", "b": "19,0,20,20" } }""")]
    [InlineData("""{ "regions": { "a": "0,0,15,20" } }""")]
    [InlineData("""{ "regions": { "a": "0,0,20,257" } }""")]
    [InlineData("""{ "regions": { "A": "0,0,20,20" } }""")]
    [InlineData("""{ "regions": { "a": "0,0,20,20", "a": "50,0,20,20" } }""")]
    [InlineData("""{ "regions": { "a": "0,0,20" } }""")]
    [InlineData("""{ "regions": { "a": "0,0,20,x" } }""")]
    [InlineData("""{ "regions": { "a": 5 } }""")]
    [InlineData("""{ "regions": [] }""")]
    [InlineData("""{ "regions": {}, "other": 1 }""")]
    [InlineData("""{ }""")]
    [InlineData("[]")]
    [InlineData("not json")]
    public void RefusesAFileThatBreaksTheRules(string json) => Assert.Throws<FormatException>(() => Parse(json));
}
