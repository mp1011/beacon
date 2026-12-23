namespace Beacon.SpriteStabilizer.Tests.Commands.Rebuild;

public class FindHolesTests
{
    private static IReadOnlyList<PixelPoint> Holes(RgbaImage keyframe, RgbaImage generated, params RecipePart[] parts)
    {
        var recipe = new StabilizeRecipe(Keyframe: 0, parts, Kept: [], Fixes: []);
        var rebuilt = new RebuildFrame(new FindGapFill()).Execute(generated: [keyframe, generated], recipe, frame: 1);
        return new FindHoles().Execute(generated, rebuilt);
    }

    private static RecipePart Part(IReadOnlySet<PixelPoint> mask, int dx, int dy) => new(
        Name: "part",
        mask,
        AttachedTo: null,
        Offsets: [new PixelPoint(X: 0, Y: 0), new PixelPoint(X: dx, Y: dy)]
    );

    [Fact]
    public void A_transparent_pixel_newly_shut_in_is_a_hole()
    {
        var keyframe = TextSprite.Draw("aaa.", "a.a.", "aaa.", "....");
        var generated = TextSprite.Draw("bbb.", "bbb.", "bbb.", "....");

        var holes = Holes(keyframe, generated, Part(TextSprite.Mask(x: 1, y: 1, width: 1, height: 1), dx: 0, dy: 0));

        Assert.Equal(expected: [new PixelPoint(X: 1, Y: 1)], actual: holes);
    }

    [Fact]
    public void A_seam_opened_between_a_part_and_the_generated_art_is_a_hole()
    {
        var keyframe = TextSprite.Draw("aa..", "....");
        var generated = TextSprite.Draw("bbbb", "....");

        // The mask's transparent column clears one generated pixel between the part and the rest.
        var holes = Holes(keyframe, generated, Part(TextSprite.Mask(x: 0, y: 0, width: 3, height: 1), dx: 0, dy: 0));

        Assert.Equal(expected: [new PixelPoint(X: 2, Y: 0)], actual: holes);
    }

    [Fact]
    public void Gaps_the_generated_frame_already_had_are_not_holes()
    {
        var frame = TextSprite.Draw("aaa", "a.a", "aaa");

        Assert.Empty(Holes(keyframe: frame, generated: frame, Part(
            TextSprite.Mask(x: 0, y: 0, width: 3, height: 1),
            dx: 0,
            dy: 0
        )));
    }
}
