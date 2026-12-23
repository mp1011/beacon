namespace Beacon.SpriteStabilizer.Tests.Commands.Rebuild;

public class RebuildFrameTests
{
    private readonly RebuildFrame _rebuild = new(new FindGapFill());

    private static RecipePart Part(IReadOnlySet<PixelPoint> mask, int? attachedTo, params PixelPoint?[] offsets) =>
        new(Name: "part", mask, attachedTo, offsets);

    private static StabilizeRecipe Recipe(params RecipePart[] parts) => new(Keyframe: 0, parts, Kept: [], Fixes: []);

    private static PixelPoint At(string point) =>
        new(X: int.Parse(point.Split(",")[0]), Y: int.Parse(point.Split(",")[1]));

    [Fact]
    public void A_masked_part_is_the_keyframes_pixels_moved_and_the_rest_stays_as_generated()
    {
        var generated = new[]
        {
            TextSprite.Draw(".ab.", ".cd.", ".ee.", "...."),
            TextSprite.Draw("....", ".ax.", ".yd.", "f..g"),
        };
        var recipe = Recipe(Part(TextSprite.Mask(
            x: 0,
            y: 0,
            width: 4,
            height: 2
        ), attachedTo: null, At("0,0"), At("0,1")));

        var rebuilt = _rebuild.Execute(generated, recipe, frame: 1);

        Assert.Equal(expected: ["....", ".ab.", ".cd.", "f..g"], actual: TextSprite.Read(rebuilt.Image));
    }

    [Fact]
    public void A_moved_part_clears_what_the_generator_drew_under_its_whole_mask()
    {
        var generated = new[] { TextSprite.Draw("a..", "..."), TextSprite.Draw("axx", "x.x") };
        var recipe = Recipe(Part(TextSprite.Mask(
            x: 0,
            y: 0,
            width: 3,
            height: 1
        ), attachedTo: null, At("0,0"), At("0,0")));

        var rebuilt = _rebuild.Execute(generated, recipe, frame: 1);

        Assert.Equal(expected: ["a..", "x.x"], actual: TextSprite.Read(rebuilt.Image));
    }

    [Fact]
    public void A_frame_with_no_offset_leaves_the_part_as_generated()
    {
        var generated = new[] { TextSprite.Draw("ab"), TextSprite.Draw("xy") };
        var recipe = Recipe(Part(TextSprite.Mask(x: 0, y: 0, width: 2, height: 1), attachedTo: null, At("0,0"), null));

        Assert.Equal(expected: ["xy"], actual: TextSprite.Read(_rebuild.Execute(generated, recipe, frame: 1).Image));
    }

    [Fact]
    public void A_part_moving_away_from_its_neighbor_leaves_its_edge_behind_to_bridge_the_gap()
    {
        var generated = new[] { TextSprite.Draw("abcde..."), TextSprite.Draw("xxxxxxx.") };
        var body = Part(TextSprite.Mask(x: 0, y: 0, width: 2, height: 1), attachedTo: null, At("0,0"), At("0,0"));
        var knife = Part(TextSprite.Mask(x: 2, y: 0, width: 6, height: 1), attachedTo: 0, At("0,0"), At("2,0"));

        var rebuilt = _rebuild.Execute(generated, Recipe(body, knife), frame: 1);

        Assert.Equal(expected: ["abcdcde."], actual: TextSprite.Read(rebuilt.Image));
        Assert.Equal(expected: PixelSource.Bridge, actual: rebuilt.OwnerAt(x: 2, y: 0).Source);
        Assert.Equal(expected: new PixelOwner(PixelSource.Part, Part: 1), actual: rebuilt.OwnerAt(x: 4, y: 0));
    }

    [Fact]
    public void A_part_moving_into_its_neighbor_covers_it_and_leaves_no_copy_of_its_far_end()
    {
        var generated = new[] { TextSprite.Draw("abcde."), TextSprite.Draw("xxxxxx") };
        var body = Part(TextSprite.Mask(x: 0, y: 0, width: 3, height: 1), attachedTo: null, At("0,0"), At("0,0"));
        var knife = Part(TextSprite.Mask(x: 3, y: 0, width: 2, height: 1), attachedTo: 0, At("0,0"), At("-1,0"));

        var rebuilt = _rebuild.Execute(generated, Recipe(body, knife), frame: 1);

        Assert.Equal(expected: ["abde.x"], actual: TextSprite.Read(rebuilt.Image));
    }

    [Fact]
    public void An_unattached_part_leaves_generated_pixels_where_it_was()
    {
        var generated = new[] { TextSprite.Draw("ab.."), TextSprite.Draw("xyzw") };
        var recipe = Recipe(Part(TextSprite.Mask(
            x: 0,
            y: 0,
            width: 2,
            height: 1
        ), attachedTo: null, At("0,0"), At("2,0")));

        Assert.Equal(expected: ["xyab"], actual: TextSprite.Read(_rebuild.Execute(generated, recipe, frame: 1).Image));
    }

    [Fact]
    public void Kept_areas_go_back_to_the_generated_frame_over_any_part()
    {
        var generated = new[] { TextSprite.Draw("abc"), TextSprite.Draw("x.z") };
        var recipe = Recipe(Part(TextSprite.Mask(
            x: 0,
            y: 0,
            width: 3,
            height: 1
        ), attachedTo: null, At("0,0"), At("0,0"))) with
        {
            Kept = [new KeptArea(Frame: 1, TextSprite.Mask(x: 1, y: 0, width: 2, height: 1))],
        };

        Assert.Equal(expected: ["a.z"], actual: TextSprite.Read(_rebuild.Execute(generated, recipe, frame: 1).Image));
        Assert.Equal(expected: ["abc"], actual: TextSprite.Read(_rebuild.Execute(generated, recipe, frame: 0).Image));
    }

    [Fact]
    public void A_fix_on_the_keyframe_reaches_the_copies_and_one_on_another_frame_stays_there()
    {
        var generated = new[] { TextSprite.Draw("abc"), TextSprite.Draw("xyz"), TextSprite.Draw("xyz") };
        var mask = TextSprite.Mask(x: 0, y: 0, width: 2, height: 1);
        var recipe = Recipe(Part(mask, attachedTo: null, At("0,0"), At("0,0"), At("0,0"))) with
        {
            Fixes =
            [
                new PixelFix(Frame: 0, At("0,0"), TextSprite.ColorOf('k')),
                new PixelFix(Frame: 1, At("1,0"), TextSprite.ColorOf('m')),
            ],
        };

        var frames = Enumerable.Range(start: 0, count: 3)
            .Select(frame => TextSprite.Read(_rebuild.Execute(generated, recipe, frame).Image).Single());

        Assert.Equal(expected: ["kbc", "kmz", "kbz"], actual: frames);
        Assert.Equal(expected: ["abc"], actual: TextSprite.Read(generated[0]));
    }

    [Fact]
    public void Opaque_pixels_pushed_out_of_the_frame_are_counted()
    {
        var generated = new[] { TextSprite.Draw("abc."), TextSprite.Draw("....") };
        var recipe = Recipe(Part(TextSprite.Mask(
            x: 0,
            y: 0,
            width: 4,
            height: 1
        ), attachedTo: null, At("0,0"), At("2,0")));

        var rebuilt = _rebuild.Execute(generated, recipe, frame: 1);

        Assert.Equal(expected: ["..ab"], actual: TextSprite.Read(rebuilt.Image));
        Assert.Equal(expected: 1, actual: rebuilt.CutOff);
    }
}
