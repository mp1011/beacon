namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class FormatAnimationJsonTests
{
    private readonly FormatAnimationJson _format = new();

    [Fact]
    public void WritesEveryAnimationVariantAndFrame()
    {
        var a = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4),
            Hitbox: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8),
            Origin: new PixelPoint(X: 9, Y: 10)
        );
        var b = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
            Hitbox: new PixelRect(X: 0, Y: 0, Width: 1, Height: 1),
            Origin: new PixelPoint(X: 0, Y: 1)
        );
        var document = new AnimationDocument(
            path: "unused.json",
            animations: new OrderedDictionary<string, List<List<SpriteFrame>>>
            {
                ["one"] = [[a, b], [b]],
                ["two"] = [[a]],
            }
        );

        const string expected = """
            {
                "animations":
                {
                    "one":
                    {
                        "cells":
                        [
                            [
                                {
                                    "region": "1,2,3,4",
                                    "hitbox": "5,6,7,8",
                                    "origin": "9,10"
                                },
                                {
                                    "region": "0,0,1,1",
                                    "hitbox": "0,0,1,1",
                                    "origin": "0,1"
                                }
                            ],
                            [
                                {
                                    "region": "0,0,1,1",
                                    "hitbox": "0,0,1,1",
                                    "origin": "0,1"
                                }
                            ]
                        ]
                    },
                    "two":
                    {
                        "cells":
                        [
                            [
                                {
                                    "region": "1,2,3,4",
                                    "hitbox": "5,6,7,8",
                                    "origin": "9,10"
                                }
                            ]
                        ]
                    }
                }
            }

            """;

        Assert.Equal(expected.Replace(oldValue: "\r\n", newValue: "\n"), actual: _format.Execute(document));
    }

    [Fact]
    public void WritesTheDurationsThatAreSetAtEachLevel()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4),
            Hitbox: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8),
            Origin: new PixelPoint(X: 9, Y: 10),
            Duration: 3
        );
        var document = new AnimationDocument(
            path: "unused.json",
            animations: new OrderedDictionary<string, List<List<SpriteFrame>>> { ["one"] = [[frame]] },
            duration: 6,
            animationDurations: new Dictionary<string, int> { ["one"] = 4 }
        );

        const string expected = """
            {
                "duration": 6,
                "animations":
                {
                    "one":
                    {
                        "duration": 4,
                        "cells":
                        [
                            [
                                {
                                    "region": "1,2,3,4",
                                    "hitbox": "5,6,7,8",
                                    "origin": "9,10",
                                    "duration": 3
                                }
                            ]
                        ]
                    }
                }
            }

            """;

        Assert.Equal(expected.Replace(oldValue: "\r\n", newValue: "\n"), actual: _format.Execute(document));
    }

    [Fact]
    public void WritesAWeakspotHitboxAfterTheDamageHitbox()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4),
            Hitbox: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8),
            Origin: new PixelPoint(X: 9, Y: 10)
        )
        {
            DamageHitbox = new PixelRect(X: 11, Y: 12, Width: 13, Height: 14),
            WeakspotHitbox = new PixelRect(X: 15, Y: 16, Width: 17, Height: 18),
        };
        var document = new AnimationDocument(
            path: "unused.json",
            animations: new OrderedDictionary<string, List<List<SpriteFrame>>> { ["one"] = [[frame]] }
        );

        var lines = _format.Execute(document).Split('\n').Select(line => line.Trim()).ToList();

        var damage = lines.IndexOf("""
            "damage_hitbox": "11,12,13,14",
            """);
        Assert.Equal(
            expected: """
                "weakspot_hitbox": "15,16,17,18",
                """,
            actual: lines[damage + 1]
        );
    }

    [Fact]
    public void WritesADamageHitboxAfterTheHitbox()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4),
            Hitbox: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8),
            Origin: new PixelPoint(X: 9, Y: 10)
        ) { DamageHitbox = new PixelRect(X: 11, Y: 12, Width: 13, Height: 14) };
        var document = new AnimationDocument(
            path: "unused.json",
            animations: new OrderedDictionary<string, List<List<SpriteFrame>>> { ["one"] = [[frame]] }
        );

        var lines = _format.Execute(document).Split('\n').Select(line => line.Trim()).ToList();

        var hitbox = lines.IndexOf("""
            "hitbox": "5,6,7,8",
            """);
        Assert.Equal(
            expected: [
                """
                "damage_hitbox": "11,12,13,14",
                """,
                """
                "origin": "9,10"
                """,
            ],
            actual: lines.Skip(hitbox + 1).Take(2)
        );
    }
}
