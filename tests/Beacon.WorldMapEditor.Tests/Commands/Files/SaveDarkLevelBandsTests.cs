namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveDarkLevelBandsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    private readonly DarkLevelBands _bands = TestEditing.Bands();
    private readonly EditorState _state;

    public SaveDarkLevelBandsTests() =>
        _state = new EditorState { DarkBandsPath = Path.Combine(_folder, path2: "dark_level_bands.json") };

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    /// <summary>
    /// A band file laid out as the shipped one is, with <paramref name="second"/> as level 1's bound and with values the
    /// editor does not hold (<c>note</c>) or would write differently (<c>1.50</c>).
    /// </summary>
    private static string Json(int second)
    {
        var bounds = new int?[] { 2, second, 10, 20, 30, null };
        var bands = bounds.Select(bound =>
            $"    {{\n{(bound is null ? "" : $"      \"upToDistance\": {bound},\n")}      \"staminaLimit\": 9,\n"
            + "      \"speedMultiplier\": 1.50\n    }");
        var joined = string.Join(separator: ",\n", values: bands);
        return $"{{\n  \"killDistance\": 1,\n  \"note\": \"kept\",\n  \"bands\": [\n{joined}\n  ]\n}}\n";
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void ChangesOnlyTheBoundsAndKeepsTheLineEndings(string newLine)
    {
        File.WriteAllText(_state.DarkBandsPath, contents: Json(second: 5).ReplaceLineEndings(newLine));
        new SetDarkBandBound(_bands).Execute(_state, level: 1, distance: 7);

        new SaveDarkLevelBands(_bands).Execute(_state);

        Assert.Equal(
            expected: Json(second: 7).ReplaceLineEndings(newLine),
            actual: File.ReadAllText(_state.DarkBandsPath)
        );
        Assert.False(_state.DarkBandsEdited);
    }

    [Fact]
    public void LeavesTheFileAloneWhenNoBoundWasEdited()
    {
        // Changed on disk since it was read.
        File.WriteAllText(_state.DarkBandsPath, contents: Json(second: 8));

        new SaveDarkLevelBands(_bands).Execute(_state);

        Assert.Equal(expected: Json(second: 8), actual: File.ReadAllText(_state.DarkBandsPath));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("[]")]
    [InlineData("""{ "bands": [ { "upToDistance": 2 } ] }""")]
    public void RefusesAFileItCannotUpdateNamingItAndStaysEdited(string json)
    {
        File.WriteAllText(_state.DarkBandsPath, contents: json);
        new SetDarkBandBound(_bands).Execute(_state, level: 1, distance: 7);

        var error = Assert.Throws<IOException>(() => new SaveDarkLevelBands(_bands).Execute(_state));

        Assert.Contains(expectedSubstring: _state.DarkBandsPath, actualString: error.Message);
        Assert.Equal(expected: json, actual: File.ReadAllText(_state.DarkBandsPath));
        Assert.True(_state.DarkBandsEdited);
    }
}
