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

    [Fact]
    public void IsTheSeaFloorWithoutMountainsOrRoughness()
    {
        var settings = TestWorlds.Settings() with { MountainCount = 0, RoughnessAmplitude = 0 };

        Assert.All(collection: Generate(settings), action: y => Assert.Equal(expected: settings.SeaFloorY, actual: y));
    }

    [Fact]
    public void RoughensTheSeaFloor()
    {
        var surface = Generate(TestWorlds.Settings() with { MountainCount = 0 });

        Assert.True(surface.Distinct().Count() > 1);
    }

    [Fact]
    public void StaysWithinTheSurfaceRange()
    {
        var settings = TestWorlds.Settings() with { MinSurfaceY = -10, MaxSurfaceY = 22, RoughnessAmplitude = 30 };

        Assert.All(
            collection: Generate(settings),
            action: y => Assert.InRange(actual: y, low: settings.MinSurfaceY, high: settings.MaxSurfaceY)
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void LimitsTheStepBetweenColumns(int maxStep)
    {
        var rough = TestWorlds.Settings() with { RoughnessAmplitude = 30, RoughnessWavelength = 8 };
        Assert.True(LargestStep(Generate(rough)) > maxStep);

        Assert.True(LargestStep(Generate(rough with { MaxStep = maxStep })) <= maxStep);
    }

    [Theory]
    [InlineData(50, -30)]
    [InlineData(500, -80)]
    public void RaisesAMountainByItsHeightUpToTheClamp(int height, int highest)
    {
        var settings = TestWorlds.Settings() with
        {
            MountainCount = 1,
            MountainHeightMin = height,
            MountainHeightMax = height,
            RoughnessAmplitude = 0,
        };

        Assert.Equal(expected: highest, actual: Generate(settings).Min());
    }
}
