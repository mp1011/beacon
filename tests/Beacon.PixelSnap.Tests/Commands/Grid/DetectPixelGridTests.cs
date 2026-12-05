namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class DetectPixelGridTests
{
    private readonly DetectPixelGrid _sut = new(new MeasureEdgeProfile(), new ScoreGridAxis());

    [Theory]
    [InlineData(8.0, 0.0, 0.0)]
    [InlineData(6.0, 2.0, 4.0)]
    [InlineData(7.5, 0.0, 0.0)]
    [InlineData(5.25, 3.0, 1.5)]
    public void Finds_the_size_and_offset_of_an_upscaled_image(double size, double offsetX, double offsetY)
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(30, 24), size, offsetX, offsetY);

        var best = _sut.Execute(source, null, null, null)[0].Grid;

        Assert.Equal(size, best.PixelSize, 0.05);
        AssertOffset(offsetX, best.OffsetX, size);
        AssertOffset(offsetY, best.OffsetY, size);
    }

    [Fact]
    public void Lists_distinct_runner_up_sizes_after_the_best()
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(30, 24), 8);

        var candidates = _sut.Execute(source, null, null, null);

        Assert.True(candidates.Count > 1);
        Assert.True(candidates[0].Score > candidates[1].Score);
        Assert.All(candidates.Skip(1), c => Assert.True(Math.Abs(c.Grid.PixelSize - 8) > 0.25));
    }

    [Fact]
    public void A_given_size_is_kept_and_its_offset_found()
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(30, 24), 8, 3, 5);

        var candidates = _sut.Execute(source, 8, null, null);

        var only = Assert.Single(candidates);
        Assert.Equal(8, only.Grid.PixelSize);
        AssertOffset(3, only.Grid.OffsetX, 8);
        AssertOffset(5, only.Grid.OffsetY, 8);
    }

    [Fact]
    public void A_given_size_and_offset_are_scored_as_is()
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(30, 24), 8, 3, 5);

        var right = Assert.Single(_sut.Execute(source, 8, 3, 5));
        var wrong = Assert.Single(_sut.Execute(source, 8, 7, 1));

        Assert.Equal(new PixelGrid(8, 3, 5), right.Grid);
        Assert.Equal(new PixelGrid(8, 7, 1), wrong.Grid);
        Assert.True(right.Score > wrong.Score);
    }

    [Fact]
    public void Same_image_gives_the_same_grid()
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(20, 20), 7.25, 1, 2);

        Assert.Equal(_sut.Execute(source, null, null, null), _sut.Execute(source, null, null, null));
    }

    /// <summary>Offsets are compared around the grid, so 7.9 and 0.1 are 0.2 apart at size 8.</summary>
    private static void AssertOffset(double expected, double actual, double size)
    {
        var difference = Math.Abs(expected - actual) % size;
        Assert.True(Math.Min(difference, size - difference) <= 0.5, $"offset {actual}, expected {expected}");
    }
}
