namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class DrawMountainsTests
{
    private static IReadOnlyList<Mountain> Draw(WorldGenerationSettings settings) =>
        new DrawMountains().Execute(settings, random: new Random(settings.Seed));

    [Theory]
    [InlineData(1)]
    [InlineData(400)]
    [InlineData(5000)]
    public void CoversTheWholeWidthEndToEnd(int width)
    {
        var mountains = Draw(TestWorlds.Settings() with { Width = width });

        Assert.True(mountains[0].Start <= 0);
        Assert.True(mountains[^1].Start + mountains[^1].Width >= width);
        Assert.All(
            collection: mountains.Zip(mountains.Skip(1)),
            action: pair =>
            {
                Assert.Equal(expected: pair.First.Start + pair.First.Width, actual: pair.Second.Start, tolerance: 1e-9);
                Assert.Equal(expected: pair.First.EndY, actual: pair.Second.StartY);
            }
        );
    }

    [Fact]
    public void KeepsPeaksHighValleysLowAndBothInRange()
    {
        var settings = TestWorlds.Settings() with { Width = 5000 };
        var middle = (settings.HighestY + settings.LowestY) / 2.0;

        Assert.All(
            collection: Draw(settings),
            action: mountain =>
            {
                Assert.InRange(actual: mountain.Width, low: settings.MountainWidthMin, high: settings.MountainWidthMax);
                Assert.InRange(actual: mountain.PeakY, low: settings.HighestY, high: middle - 1);
                Assert.InRange(actual: mountain.StartY, low: middle + 1, high: settings.LowestY);
                Assert.InRange(actual: mountain.EndY, low: middle + 1, high: settings.LowestY);
            }
        );
    }

    /// <summary>Otherwise the step limit would shave a steep mountain into a straight-sided triangle.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void WidensAMountainTooSteepForTheStepLimit(int maxStep)
    {
        var settings = TestWorlds.Settings() with { Width = 5000, MaxStep = maxStep };

        Assert.All(
            collection: Draw(settings),
            action: mountain =>
            {
                var relief = Math.Max(mountain.StartY, val2: mountain.EndY) - mountain.PeakY;
                var needed = Math.Min(4 * relief / maxStep, val2: settings.MountainWidthMax);
                Assert.InRange(actual: mountain.Width, low: needed - 1e-9, high: settings.MountainWidthMax);
            }
        );
    }
}
