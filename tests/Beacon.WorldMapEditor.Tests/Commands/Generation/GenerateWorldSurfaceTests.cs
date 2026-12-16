namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class GenerateWorldSurfaceTests
{
    private static int[] Generate(WorldGenerationSettings settings) =>
        new GenerateWorldSurface(new DrawMountains()).Execute(settings);

    private static int LargestStep(int[] surface) =>
        surface.Zip(surface.Skip(1)).Max(pair => Math.Abs(pair.Second - pair.First));

    [Fact]
    public void HasOneHeightPerColumn() =>
        Assert.Equal(expected: TestWorlds.Settings().Width, actual: Generate(TestWorlds.Settings()).Length);

    [Fact]
    public void RepeatsForTheSameSettings() =>
        Assert.Equal(expected: Generate(TestWorlds.Settings()), actual: Generate(TestWorlds.Settings()));

    [Fact]
    public void ChangesWithTheSeed() =>
        Assert.NotEqual(
            expected: Generate(TestWorlds.Settings()),
            actual: Generate(TestWorlds.Settings() with { Seed = 8 })
        );

    private static int LongestFlat(int[] surface)
    {
        var longest = 1;
        var run = 1;
        for (var x = 1; x < surface.Length; x++)
        {
            run = surface[x] == surface[x - 1] ? run + 1 : 1;
            longest = Math.Max(longest, val2: run);
        }

        return longest;
    }

    /// <summary>Only the few columns at the tip of a peak or the foot of a valley may share a height.</summary>
    [Theory]
    [InlineData(400, 1.0)]
    [InlineData(8000, 1.0)]
    [InlineData(8000, 3.0)]
    public void HasNoFlatAreaAtAnyWidth(int width, double sharpness)
    {
        var settings = TestWorlds.Settings() with
        {
            Width = width,
            PeakSharpness = sharpness,
            Roughness = 0,
        };

        Assert.InRange(actual: LongestFlat(Generate(settings)), low: 1, high: 20);
    }

    /// <summary>Any stretch two widest mountains long holds a whole peak and a whole valley.</summary>
    [Fact]
    public void RisesAndFallsAllTheWayAcrossAWideWorld()
    {
        var settings = TestWorlds.Settings() with { Width = 4800, Roughness = 0 };
        var middle = (settings.HighestY + settings.LowestY) / 2;

        Assert.All(
            collection: Generate(settings).Chunk(2 * settings.MountainWidthMax),
            action: stretch =>
            {
                Assert.True(stretch.Min() < middle);
                Assert.True(stretch.Max() > middle);
            }
        );
    }

    [Fact]
    public void StaysWithinTheMountainRange()
    {
        for (var seed = 0; seed < 20; seed++)
        {
            var settings = TestWorlds.Settings() with { Seed = seed, Width = 2000, Roughness = 1 };

            Assert.All(
                collection: Generate(settings),
                action: y => Assert.InRange(actual: y, low: settings.HighestY, high: settings.LowestY)
            );
        }
    }

    [Fact]
    public void NarrowsThePeaksAsTheyGetSharper()
    {
        var round = TestWorlds.Settings() with { Roughness = 0, PeakSharpness = 1 };

        var pairs = Generate(round).Zip(Generate(round with { PeakSharpness = 3 })).ToList();

        Assert.All(collection: pairs, action: pair => Assert.True(pair.Second >= pair.First));
        Assert.Contains(collection: pairs, filter: pair => pair.Second > pair.First);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void LimitsTheStepBetweenColumns(int maxStep)
    {
        var rough = TestWorlds.Settings() with { Roughness = 0.6 };
        Assert.True(LargestStep(Generate(rough)) > maxStep);

        Assert.True(LargestStep(Generate(rough with { MaxStep = maxStep })) <= maxStep);
    }

    /// <summary>Fractal: the slope keeps changing at short and long scales, far more than on the bare curve.</summary>
    [Theory]
    [InlineData(4)]
    [InlineData(16)]
    public void BreaksUpTheSlopes(int scale)
    {
        var smooth = TestWorlds.Settings() with
        {
            Width = 4000,
            MountainWidthMin = 300,
            MountainWidthMax = 500,
            Roughness = 0,
        };

        var rough = Bending(surface: Generate(smooth with { Roughness = 0.5 }), scale);

        Assert.True(rough > 1.5 * Bending(surface: Generate(smooth), scale));
    }

    /// <summary>How much the slope changes between samples taken every <paramref name="scale"/> columns.</summary>
    private static int Bending(int[] surface, int scale)
    {
        var samples = surface.Where((_, x) => x % scale == 0).ToArray();
        return Enumerable.Range(start: 1, count: samples.Length - 2)
            .Sum(i => Math.Abs(samples[i - 1] - 2 * samples[i] + samples[i + 1]));
    }
}
