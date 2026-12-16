namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldBeaconsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    [Fact]
    public void CreatesTheFolderAndKeepsTheFilesLineEndings()
    {
        var state = TestEditing.Unsaved(_folder);
        var save = new SaveWorldBeacons(new FormatWorldBeacons());

        save.Execute(state);
        var text = File.ReadAllText(state.BeaconsPath);
        File.WriteAllText(path: state.BeaconsPath, contents: text.ReplaceLineEndings("\r\n"));
        save.Execute(state);

        Assert.Equal(expected: text.ReplaceLineEndings("\r\n"), actual: File.ReadAllText(state.BeaconsPath));
    }
}
