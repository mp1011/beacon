namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldRegionsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private EditorState State()
    {
        var state = new EditorState
        {
            ConfigPath = Path.Combine(_folder, path2: "world_generation.json"),
            RegionsPath = Path.Combine(_folder, path2: "World", path3: "regions.json"),
            Settings = TestWorlds.Settings(),
            Dirty = true,
        };
        state.Regions.Add(TestEditing.Region(name: "a", x: 0, y: 0));
        return state;
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void WritesTheRegionsKeepingTheFilesLineEndings(string newLine)
    {
        var state = State();
        var json = new FormatWorldRegions().Execute(state.Regions).ReplaceLineEndings(newLine);
        Directory.CreateDirectory(Path.GetDirectoryName(state.RegionsPath)!);
        File.WriteAllText(state.RegionsPath, contents: json);

        new SaveWorldRegions(new FormatWorldRegions()).Execute(state);

        Assert.Equal(expected: json, actual: File.ReadAllText(state.RegionsPath));
    }
}
