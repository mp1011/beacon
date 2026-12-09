namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class FormatAnimationJsonTests
{
    private readonly FormatAnimationJson _format = new();

    [Theory]
    [InlineData("hero.pixels.json")]
    [InlineData("hero2.pixels.json")]
    public void AnUneditedShippedSheetComesOutUnchanged(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, name);
        var state = new EditorState();
        new OpenAnimationDocument(new ParseSpriteSheet()).Execute(state, path, new Size(128, 192));

        var original = File.ReadAllText(path).Replace("\r\n", "\n");

        Assert.Equal(original, _format.Execute(state.Document));
    }

    [Fact]
    public void WritesEveryAnimationVariantAndFrame()
    {
        var a = new SpriteFrame(new PixelRect(1, 2, 3, 4), new PixelRect(5, 6, 7, 8), new PixelPoint(9, 10));
        var b = new SpriteFrame(new PixelRect(0, 0, 1, 1), new PixelRect(0, 0, 1, 1), new PixelPoint(0, 1));
        var document = new AnimationDocument("unused.json", new OrderedDictionary<string, List<List<SpriteFrame>>>
        {
            ["one"] = [[a, b], [b]],
            ["two"] = [[a]],
        });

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

        Assert.Equal(expected.Replace("\r\n", "\n"), _format.Execute(document));
    }

    [Fact]
    public void WritesTheDurationsThatAreSetAtEachLevel()
    {
        var frame = new SpriteFrame(new PixelRect(1, 2, 3, 4), new PixelRect(5, 6, 7, 8), new PixelPoint(9, 10), Duration: 3);
        var document = new AnimationDocument(
            "unused.json",
            new OrderedDictionary<string, List<List<SpriteFrame>>> { ["one"] = [[frame]] },
            duration: 6,
            animationDurations: new Dictionary<string, int> { ["one"] = 4 });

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

        Assert.Equal(expected.Replace("\r\n", "\n"), _format.Execute(document));
    }

    [Fact]
    public void WritesASecondaryHitboxAfterTheHitbox()
    {
        var frame = new SpriteFrame(
            new PixelRect(1, 2, 3, 4), new PixelRect(5, 6, 7, 8), new PixelPoint(9, 10)) { SecondaryHitbox = new PixelRect(11, 12, 13, 14) };
        var document = new AnimationDocument("unused.json", new OrderedDictionary<string, List<List<SpriteFrame>>> { ["one"] = [[frame]] });

        var lines = _format.Execute(document).Split('\n').Select(line => line.Trim()).ToList();

        var hitbox = lines.IndexOf("""
            "hitbox": "5,6,7,8",
            """);
        Assert.Equal(
            [
                """
                "secondary_hitbox": "11,12,13,14",
                """,
                """
                "origin": "9,10"
                """,
            ],
            lines.Skip(hitbox + 1).Take(2));
    }
}
