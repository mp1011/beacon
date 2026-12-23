namespace Beacon.SpriteStabilizer.Tests.Commands.Checks;

public class ComparePartsTests
{
    private readonly RgbaImage[] _generated = [TextSprite.Draw("abc.", "def."), TextSprite.Draw("xxxx", "yyyy")];

    private readonly StabilizeRecipe _recipe = new(
        Keyframe: 0,
        Parts:
        [
            new RecipePart(
                Name: "body",
                Mask: TextSprite.Mask(x: 0, y: 0, width: 3, height: 2),
                AttachedTo: null,
                Offsets: [new PixelPoint(X: 0, Y: 0), new PixelPoint(X: 1, Y: 0)]
            ),
        ],
        Kept: [new KeptArea(Frame: 1, TextSprite.Mask(x: 1, y: 1, width: 1, height: 1))],
        Fixes: []
    );

    private RebuiltFrame[] Rebuild() =>
        [.. new[] { 0, 1 }.Select(frame => new RebuildFrame(new FindGapFill()).Execute(_generated, _recipe, frame))];

    [Fact]
    public void A_rebuilt_frame_has_no_differences_and_says_what_it_skipped()
    {
        var rebuilt = Rebuild();

        var difference = Assert.Single(new CompareParts().Execute(
            sheetFrames: [.. rebuilt.Select(f => f.Image)],
            rebuilt,
            _recipe
        ));

        Assert.Equal(expected: 1, actual: difference.Frame);
        Assert.Empty(difference.Different);
        Assert.Equal(expected: 5, actual: difference.Compared);
        Assert.Equal(expected: 1, actual: difference.Skipped);
    }

    [Fact]
    public void A_changed_pixel_is_flagged_where_it_is_in_the_frame()
    {
        var rebuilt = Rebuild();
        var sheetFrames = new[] { rebuilt[0].Image, TextSprite.Draw("xabk", "ydef") };

        var difference = Assert.Single(new CompareParts().Execute(sheetFrames, rebuilt, _recipe));

        Assert.Equal(expected: [new PixelPoint(X: 3, Y: 0)], actual: difference.Different);
    }
}
