namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class DrawMountainsTests
{
    private static IReadOnlyList<Mountain> Draw(WorldGenerationSettings settings) =>
        new DrawMountains().Execute(settings, random: new Random(settings.Seed));

    [Fact]
    public void DrawsTheAskedNumberWithinTheRanges()
    {
        var settings = TestWorlds.Settings();

        var mountains = Draw(settings);

        Assert.Equal(expected: settings.MountainCount, actual: mountains.Count);
        Assert.All(
            collection: mountains,
            action: mountain =>
            {
                Assert.InRange(actual: mountain.Center, low: 0, high: settings.Width - 1);
                Assert.InRange(actual: mountain.Width, low: settings.MountainWidthMin, high: settings.MountainWidthMax);
                Assert.InRange(
                    actual: mountain.Height,
                    low: settings.MountainHeightMin,
                    high: settings.MountainHeightMax
                );
            }
        );
    }

    [Fact]
    public void KeepsPeaksApart()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            var centers = Draw(TestWorlds.Settings() with { Seed = seed, MountainCount = 5, MountainMinSpacing = 50 })
                .Select(mountain => mountain.Center)
                .Order()
                .ToList();

            var gaps = centers.Zip(second: centers.Skip(1), resultSelector: (first, second) => second - first);
            Assert.All(collection: gaps, action: gap => Assert.True(gap >= 50));
        }
    }

    [Fact]
    public void LeavesOutPeaksThatCannotBeSpaced()
    {
        var mountains = Draw(TestWorlds.Settings() with { MountainCount = 10, MountainMinSpacing = 1000 });

        Assert.Single(mountains);
    }
}
