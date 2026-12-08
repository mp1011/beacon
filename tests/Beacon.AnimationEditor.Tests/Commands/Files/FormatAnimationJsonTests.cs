namespace Beacon.AnimationEditor.Tests.Commands.Files;

public class FormatAnimationJsonTests
{
    private readonly FormatAnimationJson _format = new();

    [Fact]
    public void AnUneditedShippedSheetComesOutUnchanged()
    {
        var state = new EditorState();
        new OpenAnimationDocument(new ParseSpriteSheet()).Execute(state, TestSheets.HeroJsonPath, new Size(128, 192));

        var original = File.ReadAllText(TestSheets.HeroJsonPath).Replace("\r\n", "\n");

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
                "one":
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
                ],
                "two":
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

            """;

        Assert.Equal(expected.Replace("\r\n", "\n"), _format.Execute(document));
    }
}
