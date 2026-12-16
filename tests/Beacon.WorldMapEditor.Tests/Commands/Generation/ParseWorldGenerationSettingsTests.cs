namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class ParseWorldGenerationSettingsTests
{
    private readonly ParseWorldGenerationSettings _parse = new(new ValidateWorldGenerationSettings());

    private static readonly Dictionary<string, string> Valid = new()
    {
        ["seed"] = "11",
        ["width"] = "300",
        ["topY"] = "-90",
        ["bottomY"] = "70",
        ["minSurfaceY"] = "-80",
        ["maxSurfaceY"] = "60",
        ["seaFloorY"] = "25",
        ["mountainCount"] = "4",
        ["mountainMinSpacing"] = "33",
        ["mountainWidthMin"] = "21",
        ["mountainWidthMax"] = "99",
        ["mountainHeightMin"] = "12",
        ["mountainHeightMax"] = "88",
        ["peakSharpness"] = "1.25",
        ["roughnessAmplitude"] = "3.5",
        ["roughnessWavelength"] = "48.5",
        ["roughnessOctaves"] = "2",
        ["maxStep"] = "5",
    };

    public static TheoryData<string> FieldNames => new(Valid.Keys);

    /// <summary>The valid config with one field replaced, or removed if the value is null.</summary>
    private static string Json(string? field = null, string? value = null)
    {
        var fields = new Dictionary<string, string>(Valid);
        if (field is not null && value is null)
        {
            fields.Remove(field);
        }
        else if (field is not null)
        {
            fields[field] = value!;
        }

        return "{" + string.Join(separator: ",", values: fields.Select(pair => $"\"{pair.Key}\": {pair.Value}")) + "}";
    }

    [Fact]
    public void ReadsEveryField()
    {
        var settings = _parse.Execute(Json());

        Assert.Equal(
            expected: new WorldGenerationSettings(
                Seed: 11,
                Width: 300,
                TopY: -90,
                BottomY: 70,
                MinSurfaceY: -80,
                MaxSurfaceY: 60,
                SeaFloorY: 25,
                MountainCount: 4,
                MountainMinSpacing: 33,
                MountainWidthMin: 21,
                MountainWidthMax: 99,
                MountainHeightMin: 12,
                MountainHeightMax: 88,
                PeakSharpness: 1.25,
                RoughnessAmplitude: 3.5,
                RoughnessWavelength: 48.5,
                RoughnessOctaves: 2,
                MaxStep: 5
            ),
            actual: settings
        );
    }

    [Theory]
    [MemberData(nameof(FieldNames))]
    public void RejectsAMissingField(string field) =>
        Assert.Throws<FormatException>(() => _parse.Execute(Json(field)));

    [Theory]
    [MemberData(nameof(FieldNames))]
    public void RejectsAFieldThatIsNotANumber(string field) =>
        Assert.Throws<FormatException>(() => _parse.Execute(Json(field, value: "\"5\"")));

    [Theory]
    [InlineData("mountainWidthMin", "100")]
    [InlineData("mountainHeightMin", "89")]
    [InlineData("minSurfaceY", "61")]
    [InlineData("topY", "-80")]
    [InlineData("bottomY", "60")]
    [InlineData("width", "0")]
    [InlineData("mountainCount", "0")]
    [InlineData("mountainWidthMin", "0")]
    [InlineData("roughnessOctaves", "0")]
    [InlineData("roughnessWavelength", "0")]
    [InlineData("peakSharpness", "0")]
    [InlineData("roughnessAmplitude", "-1")]
    [InlineData("roughnessAmplitude", "1e999")]
    [InlineData("mountainMinSpacing", "-1")]
    [InlineData("mountainHeightMin", "-1")]
    [InlineData("maxStep", "-1")]
    [InlineData("seed", "1.5")]
    public void RejectsABrokenRule(string field, string value) =>
        Assert.Throws<FormatException>(() => _parse.Execute(Json(field, value)));

    [Theory]
    [InlineData("not json")]
    [InlineData("[1]")]
    public void RejectsTextThatIsNotASettingsObject(string json) =>
        Assert.Throws<FormatException>(() => _parse.Execute(json));
}
