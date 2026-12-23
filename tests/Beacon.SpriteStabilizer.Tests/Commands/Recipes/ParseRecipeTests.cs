namespace Beacon.SpriteStabilizer.Tests.Commands.Recipes;

public class ParseRecipeTests
{
    private static readonly SpriteFrame[] Frames =
        [.. Enumerable.Range(start: 0, count: 3).Select(i => TextSprite.Frame(x: i * 8, y: 0, width: 8, height: 6))];

    private const string Good = """
        {
          "animations": {
            "walk": {
              "keyframe": 1,
              "parts": [
                { "name": "body", "mask": { "0-2": "1-5", "3": "2,4-5" }, "offsets": ["0,1", "0,0", null] },
                { "name": "knife", "mask": { "1": "5-7" }, "attached_to": "body", "offsets": ["1,1", "0,0", "-1,0"] }
              ],
              "keep": [ { "frame": 2, "mask": { "4": "0-1" } } ],
              "fixes": [ { "frame": 1, "at": "3,2", "color": "#0a14FF" }, { "frame": 0, "at": "0,0", "color": "transparent" } ]
            }
          }
        }
        """;

    private static StabilizeRecipe Parse(string json) =>
        new ParseRecipe(
            new ReadRecipeFields(),
            new ParseParts(new ReadRecipeFields(), new ParseMask()),
            new ParseMask()
        ).Execute(json, animation: "walk", Frames);

    [Fact]
    public void Reads_the_keyframe_parts_kept_areas_and_fixes()
    {
        var recipe = Parse(Good);

        Assert.Equal(expected: 1, actual: recipe.Keyframe);
        Assert.Equal(expected: ["body", "knife"], actual: recipe.Parts.Select(part => part.Name));
        Assert.Equal(
            expected: [new PixelPoint(X: 0, Y: 1), new PixelPoint(X: 0, Y: 0), null],
            actual: recipe.Parts[0].Offsets
        );
        Assert.Null(recipe.Parts[0].AttachedTo);
        Assert.Equal(expected: 0, actual: recipe.Parts[1].AttachedTo);
        Assert.Contains(expected: new PixelPoint(X: 2, Y: 3), collection: recipe.Parts[0].Mask);
        Assert.DoesNotContain(expected: new PixelPoint(X: 3, Y: 3), collection: recipe.Parts[0].Mask);
        Assert.Equal(expected: 2, actual: Assert.Single(recipe.Kept).Mask.Count);
        Assert.Equal(expected: new Rgba(R: 10, G: 20, B: 255, A: 255), actual: recipe.Fixes[0].Color);
        Assert.Equal(expected: Rgba.Transparent, actual: recipe.Fixes[1].Color);
    }

    [Fact]
    public void A_pixel_named_by_two_parts_belongs_to_the_later_one()
    {
        var parts = Parse(Good).Parts;
        var shared = new PixelPoint(X: 5, Y: 1);

        Assert.DoesNotContain(expected: shared, collection: parts[0].Mask);
        Assert.Contains(expected: shared, collection: parts[1].Mask);
    }

    [Fact]
    public void A_recipe_with_no_parts_is_allowed()
    {
        var recipe = Parse("""{ "animations": { "walk": { "keyframe": 0 } } }""");

        Assert.Empty(recipe.Parts);
    }

    [Theory]
    [InlineData("\"walk\"", "\"run\"", "run")]
    [InlineData("\"keyframe\": 1", "\"keyframe\": 3", "keyframe")]
    [InlineData("[\"0,1\", \"0,0\", null]", "[\"0,1\", \"0,0\"]", "3")]
    [InlineData("[\"0,1\", \"0,0\", null]", "[\"0,1\", \"1,0\", null]", "keyframe")]
    [InlineData("[\"0,1\", \"0,0\", null]", "[\"0,1\", null, null]", "keyframe")]
    [InlineData("[\"0,1\", \"0,0\", null]", "[\"zero\", \"0,0\", null]", "zero")]
    [InlineData("\"5-7\"", "\"5-8\"", "8")]
    [InlineData("\"5-7\"", "\"7-5\"", "7-5")]
    [InlineData("\"5-7\"", "\"five\"", "five")]
    [InlineData("\"attached_to\": \"body\"", "\"attached_to\": \"bdy\"", "bdy")]
    [InlineData("\"name\": \"knife\"", "\"name\": \"body\"", "body")]
    [InlineData("\"attached_to\"", "\"atached_to\"", "atached_to")]
    [InlineData("#0a14FF", "blue", "blue")]
    [InlineData("\"at\": \"3,2\"", "\"at\": \"3,6\"", "3,6")]
    [InlineData("\"frame\": 2", "\"frame\": 7", "7")]
    [InlineData("\"frame\": 2", "\"frame\": 1", "keyframe")]
    [InlineData("{ \"1\": \"5-7\" }", "{ }", "knife")]
    [InlineData("\"name\": \"knife\", ", "", "name")]
    public void A_bad_recipe_says_what_is_wrong(string good, string bad, string mentioned)
    {
        Assert.Contains(expectedSubstring: good, actualString: Good);

        var error = Assert.Throws<FormatException>(() => Parse(Good.Replace(oldValue: good, newValue: bad)));

        Assert.Contains(expectedSubstring: mentioned, actualString: error.Message);
    }

    [Fact]
    public void Text_that_is_not_json_is_a_format_error() => Assert.Throws<FormatException>(() => Parse("{ nope"));
}
