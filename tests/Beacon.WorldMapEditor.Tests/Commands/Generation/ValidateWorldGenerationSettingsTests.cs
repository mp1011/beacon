namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class ValidateWorldGenerationSettingsTests
{
    private readonly ValidateWorldGenerationSettings _validate = new();

    [Fact]
    public void AcceptsValidSettings() => Assert.Null(_validate.Execute(TestWorlds.Settings()));

    [Fact]
    public void NamesTheBrokenRule() =>
        Assert.Contains(
            expectedSubstring: "mountainWidthMin",
            actualString: _validate.Execute(TestWorlds.Settings() with { MountainWidthMin = 121 })
        );

    public static TheoryData<WorldGenerationSettings> OutOfOrder => new(
        TestWorlds.Settings() with { TopY = -80 },
        TestWorlds.Settings() with { LowestY = 50 },
        TestWorlds.Settings() with { HighestY = 40 }
    );

    [Theory]
    [MemberData(nameof(OutOfOrder))]
    public void RejectsAMountainRangeOutsideTheWorldOrEmpty(WorldGenerationSettings settings) =>
        Assert.NotNull(_validate.Execute(settings));

    /// <summary>Below one, the peaks would flatten out.</summary>
    [Fact]
    public void RejectsASharpnessBelowOne() =>
        Assert.NotNull(_validate.Execute(TestWorlds.Settings() with { PeakSharpness = 0.5 }));

    public static TheoryData<WorldGenerationSettings> TooLarge => new(
        TestWorlds.Settings() with { Width = ValidateWorldGenerationSettings.MaxLength + 1 },
        TestWorlds.Settings() with { TopY = int.MinValue },
        TestWorlds.Settings() with { BottomY = int.MaxValue },
        TestWorlds.Settings() with { Width = ValidateWorldGenerationSettings.MaxLength, TopY = -1000 },
        TestWorlds.Settings() with { MaxStep = int.MaxValue },
        TestWorlds.Settings() with { MountainWidthMax = ValidateWorldGenerationSettings.MaxLength + 1 }
    );

    /// <summary>A slip of the keyboard must not ask for a world that cannot be generated.</summary>
    [Theory]
    [MemberData(nameof(TooLarge))]
    public void RejectsAWorldTooLargeToGenerate(WorldGenerationSettings settings) =>
        Assert.NotNull(_validate.Execute(settings));
}
