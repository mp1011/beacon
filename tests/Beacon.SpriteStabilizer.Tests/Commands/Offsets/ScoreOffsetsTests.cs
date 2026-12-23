namespace Beacon.SpriteStabilizer.Tests.Commands.Offsets;

public class ScoreOffsetsTests
{
    private readonly RgbaImage _keyframe = TextSprite.Draw("......", ".abc..", ".def..", ".gha..", "......", "......");

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(-1, -1)]
    [InlineData(2, 0)]
    public void A_shifted_part_is_found_at_its_true_offset(int dx, int dy)
    {
        var frame = new RgbaImage(width: 6, height: 6);
        foreach (var point in TextSprite.Mask(x: 1, y: 1, width: 3, height: 3))
        {
            frame[point.X + dx, point.Y + dy] = _keyframe[point.X, point.Y];
        }

        var best = new ScoreOffsets()
            .Execute(_keyframe, frame, area: TextSprite.Mask(x: 1, y: 1, width: 3, height: 3), range: 2)[0];

        Assert.Equal(expected: new PixelPoint(X: dx, Y: dy), actual: best.Offset);
        Assert.Equal(expected: 1, actual: best.Score);
        Assert.Equal(expected: 1, actual: best.Identical);
    }

    [Fact]
    public void A_redrawn_part_still_scores_best_at_its_offset_but_below_one()
    {
        var frame = TextSprite.Draw("......", "......", "..abc.", "..dxf.", "..gha.", "......");

        var best = new ScoreOffsets()
            .Execute(_keyframe, frame, area: TextSprite.Mask(x: 1, y: 1, width: 3, height: 3), range: 2)[0];

        Assert.Equal(expected: new PixelPoint(X: 1, Y: 1), actual: best.Offset);
        Assert.InRange(actual: best.Score, low: 0.5, high: 0.9999);
        Assert.Equal(expected: 8 / 9.0, actual: best.Identical, precision: 6);
    }

    [Fact]
    public void Ties_go_to_the_smallest_move()
    {
        var flat = TextSprite.Draw("aaaaa", "aaaaa", "aaaaa");

        var best = new ScoreOffsets()
            .Execute(keyframe: flat, frame: flat, area: TextSprite.Mask(x: 2, y: 1, width: 1, height: 1), range: 1)[0];

        Assert.Equal(expected: new PixelPoint(X: 0, Y: 0), actual: best.Offset);
    }

    [Fact]
    public void An_area_with_nothing_in_it_is_refused() =>
        Assert.Throws<FormatException>(() => new ScoreOffsets().Execute(
            _keyframe,
            frame: _keyframe,
            area: TextSprite.Mask(x: 0, y: 0, width: 6, height: 1),
            range: 1
        ));
}
