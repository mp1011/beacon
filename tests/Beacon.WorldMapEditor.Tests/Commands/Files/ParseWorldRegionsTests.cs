namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class ParseWorldRegionsTests
{
    [Fact]
    public void ReadsBackWhatIsFormattedInOrder()
    {
        WorldRegion[] regions =
        [
            TestEditing.Region(name: "zeta", x: 5, y: -300, width: 16, height: 256),
            TestEditing.Region(name: "alpha", x: 100, y: 40),
        ];

        var read = TestEditing.ParseRegions().Execute(new FormatWorldRegions().Execute(regions));

        Assert.Equal(expected: regions, actual: read);
    }

    [Fact]
    public void ReadsNoRegions() =>
        Assert.Empty(TestEditing.ParseRegions().Execute(new FormatWorldRegions().Execute([])));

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
    public void RefusesAFileThatBreaksTheRules(string json) =>
        Assert.Throws<FormatException>(() => TestEditing.ParseRegions().Execute(json));
}
