namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldRegionsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private EditorState State() => TestEditing.Unsaved(_folder);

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
