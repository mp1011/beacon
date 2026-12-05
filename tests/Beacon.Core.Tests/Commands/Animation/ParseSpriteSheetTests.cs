namespace Beacon.Core.Tests.Commands.Animation;

public class ParseSpriteSheetTests
{
    private const string TwoAnimations = """
        {
            "idle": [[
                { "region": "0,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8" },
                { "region": "16,0,16,32", "hitbox": "5,9,8,23", "origin": "5,9" }
            ]],
            "walk": [[
                { "region": "0, 32, 16, 32", "hitbox": "4,8,8,24", "origin": "4,8" }
            ]]
        }
        """;

    [Fact]
    public void ReadsEveryFramesRegionHitboxAndOriginInOrder()
    {
        var sheet = new ParseSpriteSheet().Execute(TwoAnimations);

        var idle = Assert.Single(sheet.Animations["idle"]);
        Assert.Equal(
            [
                new SpriteFrame(new PixelRect(0, 0, 16, 32), new PixelRect(4, 8, 8, 24), new PixelPoint(4, 8)),
                new SpriteFrame(new PixelRect(16, 0, 16, 32), new PixelRect(5, 9, 8, 23), new PixelPoint(5, 9)),
            ],
            idle);
        Assert.Equal(new PixelRect(0, 32, 16, 32), Assert.Single(Assert.Single(sheet.Animations["walk"])).Region);
    }

    [Theory]
    [InlineData("\"region\": \"0,0,16\"")]
    [InlineData("\"region\": \"0,0,16,x\"")]
    [InlineData("\"origin\": \"1,2,3\"")]
    public void RejectsAMalformedRectangleOrPoint(string replacement)
    {
        var json = TwoAnimations.Replace(replacement.StartsWith("\"origin") ? "\"origin\": \"4,8\"" : "\"region\": \"0,0,16,32\"", replacement);

        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(json));
    }
}
