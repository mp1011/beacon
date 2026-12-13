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
            expected: [
                new SpriteFrame(
                    Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 32),
                    Hitbox: new PixelRect(X: 4, Y: 8, Width: 8, Height: 24),
                    Origin: new PixelPoint(X: 4, Y: 8)
                ),
                new SpriteFrame(
                    Region: new PixelRect(X: 16, Y: 0, Width: 16, Height: 32),
                    Hitbox: new PixelRect(X: 5, Y: 9, Width: 8, Height: 23),
                    Origin: new PixelPoint(X: 5, Y: 9)
                ),
            ],
            actual: idle
        );
        Assert.Equal(
            expected: new PixelRect(X: 0, Y: 32, Width: 16, Height: 32),
            actual: Assert.Single(Assert.Single(sheet.Animations["walk"])).Region
        );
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

        Assert.Equal(expected: 6, actual: sheet.Duration);
        Assert.Equal(expected: new Dictionary<string, int> { ["idle"] = 4 }, actual: sheet.AnimationDurations);
        Assert.Equal(expected: [2, null], actual: sheet.Animations["idle"][0].Select(f => f.Duration));
    }

    [Fact]
    public void DurationsLeftOutStayUnset()
    {
        var sheet = new ParseSpriteSheet().Execute(TwoAnimations);

        Assert.Null(sheet.Duration);
        Assert.Empty(sheet.AnimationDurations);
        Assert.All(collection: sheet.Animations["idle"][0], action: f => Assert.Null(f.Duration));
    }

    [Theory]
    [InlineData("\"duration\": 6", "\"duration\": 0")]
    [InlineData("\"duration\": 4", "\"duration\": -1")]
    [InlineData("\"duration\": 2", "\"duration\": 1.5")]
    [InlineData("\"duration\": 2", "\"duration\": \"2\"")]
    public void RejectsADurationThatIsNotAPositiveWholeNumber(string valid, string invalid)
    {
        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(Durations.Replace(
            oldValue: valid,
            newValue: invalid
        )));
    }

    [Theory]
    [InlineData("\"region\": \"0,0,16\"")]
    [InlineData("\"region\": \"0,0,16,x\"")]
    [InlineData("\"origin\": \"1,2,3\"")]
    public void RejectsAMalformedRectangleOrPoint(string replacement)
    {
        var json = TwoAnimations.Replace(
            oldValue: replacement.StartsWith("\"origin") ? "\"origin\": \"4,8\"" : "\"region\": \"0,0,16,32\"",
            newValue: replacement
        );

        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(json));
    }

    private static string OneFrame(string extra) => $$"""
        { "animations": { "attack": { "cells": [[
            { "region": "0,0,16,32", "hitbox": "4,8,8,24", "origin": "4,8"{{extra}} }
        ]] } } }
        """;

    [Theory]
    [InlineData("", null)]
    [InlineData(", \"damage_hitbox\": \"12,10,6,8\"", "12,10,6,8")]
    public void ReadsAFramesOptionalDamageHitbox(string extra, string? expected)
    {
        var frame = new ParseSpriteSheet().Execute(OneFrame(extra)).Animations["attack"][0][0];

        Assert.Equal(
            expected,
            actual: frame.DamageHitbox is { } box ? $"{box.X},{box.Y},{box.Width},{box.Height}" : null
        );
    }

    [Theory]
    [InlineData("", null)]
    [InlineData(", \"weakspot_hitbox\": \"6,2,5,4\"", "6,2,5,4")]
    public void ReadsAFramesOptionalWeakspotHitbox(string extra, string? expected)
    {
        var frame = new ParseSpriteSheet().Execute(OneFrame(extra)).Animations["attack"][0][0];

        Assert.Equal(
            expected,
            actual: frame.WeakspotHitbox is { } box ? $"{box.X},{box.Y},{box.Width},{box.Height}" : null
        );
    }

    [Fact]
    public void ADamageHitboxNeedsFourNumbers() =>
        Assert.Throws<FormatException>(() => new ParseSpriteSheet().Execute(OneFrame(", \"damage_hitbox\": \"1,2,3\"")));
}
