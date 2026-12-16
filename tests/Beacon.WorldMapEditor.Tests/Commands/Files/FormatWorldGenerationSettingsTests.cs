namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class FormatWorldGenerationSettingsTests
{
    private const string Json =
        """
        {
          "seed": 11,
          "width": 300,
          "topY": -90,
          "bottomY": 70,
          "minSurfaceY": -80,
          "maxSurfaceY": 60,
          "seaFloorY": 25,
          "mountainCount": 4,
          "mountainMinSpacing": 33,
          "mountainWidthMin": 21,
          "mountainWidthMax": 99,
          "mountainHeightMin": 12,
          "mountainHeightMax": 88,
          "peakSharpness": 2.0,
          "roughnessAmplitude": 3,
          "roughnessWavelength": 48.5,
          "roughnessOctaves": 2,
          "maxStep": 5
        }

        """;

    private readonly FormatWorldGenerationSettings _format = new();
    private readonly ParseWorldGenerationSettings _parse = new(new ValidateWorldGenerationSettings());

    [Fact]
    public void ParsingThenFormattingGivesTheSameText()
    {
        var json = Json.ReplaceLineEndings("\n");

        Assert.Equal(expected: json, actual: _format.Execute(_parse.Execute(json)));
    }

    [Fact]
    public void FormattingThenParsingGivesTheSameSettings()
    {
        var settings = TestWorlds.Settings() with { PeakSharpness = 0.1 + 0.2, RoughnessAmplitude = 1e-7 };

        Assert.Equal(expected: settings, actual: _parse.Execute(_format.Execute(settings)));
    }
}
