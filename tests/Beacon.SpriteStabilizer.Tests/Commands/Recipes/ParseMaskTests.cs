namespace Beacon.SpriteStabilizer.Tests.Commands.Recipes;

public class ParseMaskTests
{
    private static IReadOnlySet<PixelPoint> Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return new ParseMask().Execute(mask: document.RootElement, owner: "the part", width: 8, height: 6);
    }

    [Fact]
    public void Rows_and_columns_are_single_numbers_or_inclusive_ranges() => Assert.Equal(
        expected: TextSprite.Mask(
            x: 2,
            y: 1,
            width: 3,
            height: 2
        ).Append(new PixelPoint(X: 7, Y: 1)).Append(new PixelPoint(X: 7, Y: 2))
            .Append(new PixelPoint(X: 0, Y: 5)).ToHashSet(),
        actual: Parse("""{ "1-2": "2-4,7", "5": "0" }""").ToHashSet()
    );

    [Theory]
    [InlineData("""{ "6": "0" }""")]
    [InlineData("""{ "0": "8" }""")]
    [InlineData("""{ "0": "" }""")]
    [InlineData("""{ "-1": "0" }""")]
    [InlineData("""{ "0": 4 }""")]
    [InlineData("""{ }""")]
    [InlineData("[]")]
    public void Anything_else_is_an_error_naming_the_owner(string json) => Assert.Contains(
        expectedSubstring: "the part",
        actualString: Assert.Throws<FormatException>(() => Parse(json)).Message
    );
}
