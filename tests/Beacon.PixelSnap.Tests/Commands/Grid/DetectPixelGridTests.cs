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
        var source = SyntheticArt.Upscale(SyntheticArt.Art(width: 30, height: 24), pixelSize: size, offsetX, offsetY);

        var best = _sut.Execute(image: source, pixelSize: null, offsetX: null, offsetY: null)[0].Grid;

        Assert.Equal(expected: size, actual: best.PixelSize, tolerance: 0.05);
        AssertOffset(expected: offsetX, actual: best.OffsetX, size);
        AssertOffset(expected: offsetY, actual: best.OffsetY, size);
    }

    [Fact]
    public void Lists_distinct_runner_up_sizes_after_the_best()
    {
        var source = SyntheticArt.Upscale(SyntheticArt.Art(width: 30, height: 24), pixelSize: 8);

        var candidates = _sut.Execute(image: source, pixelSize: null, offsetX: null, offsetY: null);

        Assert.True(candidates.Count > 1);
        Assert.True(candidates[0].Score > candidates[1].Score);
        Assert.All(collection: candidates.Skip(1), action: c => Assert.True(Math.Abs(c.Grid.PixelSize - 8) > 0.25));
    }

    [Fact]
    public void A_given_size_is_kept_and_its_offset_found()
    {
        var source = SyntheticArt.Upscale(
            SyntheticArt.Art(width: 30, height: 24),
            pixelSize: 8,
            offsetX: 3,
            offsetY: 5
        );

        var candidates = _sut.Execute(image: source, pixelSize: 8, offsetX: null, offsetY: null);

        var only = Assert.Single(candidates);
        Assert.Equal(expected: 8, actual: only.Grid.PixelSize);
        AssertOffset(expected: 3, actual: only.Grid.OffsetX, size: 8);
        AssertOffset(expected: 5, actual: only.Grid.OffsetY, size: 8);
    }

    [Fact]
    public void A_given_size_and_offset_are_scored_as_is()
    {
        var source = SyntheticArt.Upscale(
            SyntheticArt.Art(width: 30, height: 24),
            pixelSize: 8,
            offsetX: 3,
            offsetY: 5
        );

        var right = Assert.Single(_sut.Execute(image: source, pixelSize: 8, offsetX: 3, offsetY: 5));
        var wrong = Assert.Single(_sut.Execute(image: source, pixelSize: 8, offsetX: 7, offsetY: 1));

        Assert.Equal(expected: new PixelGrid(PixelSize: 8, OffsetX: 3, OffsetY: 5), actual: right.Grid);
        Assert.Equal(expected: new PixelGrid(PixelSize: 8, OffsetX: 7, OffsetY: 1), actual: wrong.Grid);
        Assert.True(right.Score > wrong.Score);
    }

    [Fact]
    public void Same_image_gives_the_same_grid()
    {
        var source = SyntheticArt.Upscale(
            SyntheticArt.Art(width: 20, height: 20),
            pixelSize: 7.25,
            offsetX: 1,
            offsetY: 2
        );

        Assert.Equal(
            expected: _sut.Execute(image: source, pixelSize: null, offsetX: null, offsetY: null),
            actual: _sut.Execute(image: source, pixelSize: null, offsetX: null, offsetY: null)
        );
    }

    /// <summary>Offsets are compared around the grid, so 7.9 and 0.1 are 0.2 apart at size 8.</summary>
    private static void AssertOffset(double expected, double actual, double size)
    {
        var difference = Math.Abs(expected - actual) % size;
        Assert.True(
            condition: Math.Min(difference, size - difference) <= 0.5,
            userMessage: $"offset {actual}, expected {expected}"
        );
    }
}
