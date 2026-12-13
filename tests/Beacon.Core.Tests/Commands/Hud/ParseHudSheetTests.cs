namespace Beacon.Core.Tests.Commands.Hud;

public class ParseHudSheetTests
{
    private readonly HudSheet _sheet = new();

    private void Parse(string json) => new ParseHudSheet(_sheet).Execute(json);

    [Fact]
    public void ReadsEachNamedRegion()
    {
        Parse("""{ "regions": { "a": "1,2,3,4", "b": "5, 6, 7, 8" } }""");

        Assert.Equal(expected: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4), actual: _sheet.Regions["a"]);
        Assert.Equal(expected: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8), actual: _sheet.Regions["b"]);
    }

    [Theory]
    [InlineData("1,2,3")]
    [InlineData("1,2,0,4")]
    [InlineData("1,2,3,-4")]
    public void RejectsARegionThatIsNotAPositiveRectangle(string region) =>
        Assert.Throws<FormatException>(() => Parse($$"""{ "regions": { "a": "{{region}}" } }"""));
}
