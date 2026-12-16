namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldGenerationSettingsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    private readonly FormatWorldGenerationSettings _format = new();

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private EditorState State() => new()
    {
        ConfigPath = Path.Combine(_folder, path2: "world_generation.json"),
        Settings = TestWorlds.Settings(),
        Dirty = true,
    };

    [Fact]
    public void WritesTheSettingsAndClearsDirty()
    {
        var state = State();

        new SaveWorldGenerationSettings(_format).Execute(state);

        var parse = new ParseWorldGenerationSettings(new ValidateWorldGenerationSettings());
        Assert.Equal(expected: state.Settings, actual: parse.Execute(File.ReadAllText(state.ConfigPath)));
        Assert.False(state.Dirty);
    }

    /// <summary>Git may check the file out with either line ending; saving an unedited file must not change it.</summary>
    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void KeepsTheFilesLineEndings(string newLine)
    {
        var state = State();
        var json = _format.Execute(state.Settings!).ReplaceLineEndings(newLine);
        File.WriteAllText(state.ConfigPath, contents: json);
        var before = File.ReadAllBytes(state.ConfigPath);

        new SaveWorldGenerationSettings(_format).Execute(state);

        Assert.Equal(expected: before, actual: File.ReadAllBytes(state.ConfigPath));
    }
}
