namespace Beacon.Core.Tests.Commands.Animation;

public class ParseSpriteSheetTests
{
    private const string TwoAnimations = """
        {
            "animations": {
                "idle": { "cells": [[
                    { "region": "0,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8" },
                    { "region": "16,0,16,32", "hitbox": "5,9,8,23", "origin": "5,9" }
                ]] },
                "walk": { "cells": [[
                    { "region": "0, 32, 16, 32", "hitbox": "4,8,8,24", "origin": "4,8" }
                ]] }
            }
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

    private const string Durations = """
        {
            "duration": 6,
            "animations": {
                "idle": { "duration": 4, "cells": [[
                    { "region": "0,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8", "duration": 2 },
                    { "region": "16,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8" }
                ]] },
                "walk": { "cells": [] }
            }
        }
        """;

    [Fact]
    public void ReadsTheDurationsOfTheSheetItsAnimationsAndItsFrames()
    {
        var sheet = new ParseSpriteSheet().Execute(Durations);

        Assert.Equal(6, sheet.Duration);
        Assert.Equal(new Dictionary<string, int> { ["idle"] = 4 }, sheet.AnimationDurations);
        Assert.Equal([2, null], sheet.Animations["idle"][0].Select(f => f.Duration));
    }

    [Fact]
    public void DurationsLeftOutStayUnset()
    {
        var sheet = new ParseSpriteSheet().Execute(TwoAnimations);

        Assert.Null(sheet.Duration);
        Assert.Empty(sheet.AnimationDurations);
        Assert.All(sheet.Animations["idle"][0], f => Assert.Null(f.Duration));
    }

    [Theory]
    [InlineData("\"duration\": 6", "\"duration\": 0")]
    [InlineData("\"duration\": 4", "\"duration\": -1")]
    [InlineData("\"duration\": 2", "\"duration\": 1.5")]
    [InlineData("\"duration\": 2", "\"duration\": \"2\"")]
    public void RejectsADurationThatIsNotAPositiveWholeNumber(string valid, string invalid)
    {
        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(Durations.Replace(valid, invalid)));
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

    private static string OneFrame(string extra) => $$"""
        { "animations": { "attack": { "cells": [[
            { "region": "0,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8"{{extra}} }
        ]] } } }
        """;

    [Theory]
    [InlineData("", null)]
    [InlineData(", \"secondary_hitbox\": \"12,10,6,8\"", "12,10,6,8")]
    public void ReadsAFramesOptionalSecondaryHitbox(string extra, string? expected)
    {
        var frame = new ParseSpriteSheet().Execute(OneFrame(extra)).Animations["attack"][0][0];

        Assert.Equal(expected, frame.SecondaryHitbox is { } box ? $"{box.X},{box.Y},{box.Width},{box.Height}" : null);
    }

    [Fact]
    public void ASecondaryHitboxNeedsFourNumbers() =>
        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(OneFrame(", \"secondary_hitbox\": \"1,2,3\"")));
}
