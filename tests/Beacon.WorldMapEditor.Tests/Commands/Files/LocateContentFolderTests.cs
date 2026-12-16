namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class LocateContentFolderTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _root, recursive: true);

    [Fact]
    public void FindsTheContentOfTheRepositoryAbove()
    {
        var content = Directory.CreateDirectory(Path.Combine(path1: _root, path2: "src", path3: "Content")).FullName;
        File.WriteAllText(path: Path.Combine(_root, "Beacon.slnx"), contents: "");
        var start = Directory.CreateDirectory(Path.Combine(_root, "tools", "bin")).FullName;

        Assert.Equal(expected: content, actual: new LocateContentFolder().Execute(start));
    }

    [Fact]
    public void FailsOutsideARepository() =>
        Assert.Throws<DirectoryNotFoundException>(() => new LocateContentFolder().Execute(_root));
}
