namespace Beacon.SpriteStabilizer.Tests.Commands.Checks;

public class FindShiftedOutlinesTests
{
    private static readonly RgbaImage Shape = TextSprite.Draw("......", ".aaa..", ".aa...", "..aaa.", "......");

    [Fact]
    public void A_frame_whose_origin_is_a_pixel_off_is_flagged_with_the_move_that_fixes_it()
    {
        var recolored = TextSprite.Draw("......", ".bbb..", ".cb...", "..bbc.", "......");
        var frames = new[]
        {
            TextSprite.Frame(x: 0, y: 0, width: 6, height: 5, originX: 2, originY: 4),
            TextSprite.Frame(x: 6, y: 0, width: 6, height: 5, originX: 3, originY: 4),
        };

        var flagged = Assert.Single(new FindShiftedOutlines().Execute(images: [Shape, recolored], frames));

        Assert.Equal(expected: 0, actual: flagged.Frame);
        Assert.Equal(expected: 1, actual: flagged.Other);
        Assert.Equal(expected: new PixelPoint(X: 1, Y: 0), actual: flagged.Shift);
        Assert.Equal(expected: 0, actual: flagged.Shifted);
        Assert.NotEqual(expected: 0, actual: flagged.InPlace);
    }

    [Fact]
    public void Art_moved_in_its_region_with_the_origin_moved_as_much_is_fine()
    {
        var moved = TextSprite.Draw("......", "..aaa.", "..aa..", "...aaa", "......");
        var frames = new[]
        {
            TextSprite.Frame(x: 0, y: 0, width: 6, height: 5, originX: 2, originY: 4),
            TextSprite.Frame(x: 6, y: 0, width: 6, height: 5, originX: 3, originY: 4),
        };

        Assert.Empty(new FindShiftedOutlines().Execute(images: [Shape, moved], frames));
    }

    [Fact]
    public void A_different_pose_is_not_a_shift()
    {
        var pose = TextSprite.Draw("aaaaaa", "......", "a.....", "a.....", "aa....");
        var frame = TextSprite.Frame(x: 0, y: 0, width: 6, height: 5);

        Assert.Empty(new FindShiftedOutlines().Execute(images: [Shape, pose], frames: [frame, frame]));
    }

    /// <summary>The Beacon's crystal: its first frame is dull and shaped differently from the bright ones.</summary>
    [Fact]
    public void Two_frames_that_match_only_each_other_are_flagged()
    {
        var pose = TextSprite.Draw("aaaaaa", "......", "a.....", "a.....", "aa....");
        var (good, off) = (TextSprite.Frame(
            x: 0,
            y: 0,
            width: 6,
            height: 5
        ), TextSprite.Frame(x: 0, y: 0, width: 6, height: 5, originX: 1));

        var flagged = Assert.Single(new FindShiftedOutlines().Execute(
            images: [pose, Shape, Shape],
            frames: [good, good, off]
        ));

        Assert.Equal(expected: (1, 2), actual: (flagged.Frame, flagged.Other));
    }

    [Fact]
    public void An_outline_that_a_move_hardly_improves_is_not_flagged()
    {
        // A tall block that gains one row: moving it helps by less than half of what differs.
        var block = new RgbaImage(width: 20, height: 24);
        var taller = new RgbaImage(width: 20, height: 24);
        foreach (var point in TextSprite.Mask(x: 0, y: 2, width: 20, height: 20))
        {
            block[point.X, point.Y] = TextSprite.ColorOf('a');
            taller[point.X, point.Y] = TextSprite.ColorOf('a');
        }

        foreach (var point in TextSprite.Mask(
            x: 0,
            y: 22,
            width: 6,
            height: 1
        ).Concat(TextSprite.Mask(x: 0, y: 1, width: 4, height: 1)))
        {
            taller[point.X, point.Y] = TextSprite.ColorOf('a');
        }

        var frame = TextSprite.Frame(x: 0, y: 0, width: 20, height: 24);

        Assert.Empty(new FindShiftedOutlines().Execute(images: [block, taller], frames: [frame, frame]));
    }
}
