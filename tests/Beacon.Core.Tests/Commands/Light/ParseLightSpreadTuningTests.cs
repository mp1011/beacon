namespace Beacon.Core.Tests.Commands.Light;

public class ParseLightSpreadTuningTests
{
    private readonly LightSpreadTuning _tuning = new();

    private void Parse(string json) => new ParseLightSpreadTuning(_tuning).Execute(json);

    [Fact]
    public void TheFieldsOfTheJsonBecomeTheTuning()
    {
        Parse("""{ "absorption": 0.25, "distanceScale": 7, "tolerance": 0.5, "maxIterations": 12 }""");

        Assert.Equal(expected: 0.25f, actual: _tuning.Absorption);
        Assert.Equal(expected: 7f, actual: _tuning.DistanceScale);
        Assert.Equal(expected: 0.5f, actual: _tuning.Tolerance);
        Assert.Equal(expected: 12, actual: _tuning.MaxIterations);
    }

    [Fact]
    public void AMissingFieldFails()
    {
        Assert.ThrowsAny<Exception>(() => Parse("""{ "absorption": 0.25, "distanceScale": 7, "tolerance": 0.5 }"""));
    }

    [Fact]
    public void ANonPositiveAbsorptionFailsAndLeavesTheTuningAlone()
    {
        Assert.Throws<FormatException>(
            () => Parse("""{ "absorption": 0, "distanceScale": 7, "tolerance": 0.5, "maxIterations": 12 }""")
        );
        Assert.Equal(expected: new LightSpreadTuning().Absorption, actual: _tuning.Absorption);
    }
}
