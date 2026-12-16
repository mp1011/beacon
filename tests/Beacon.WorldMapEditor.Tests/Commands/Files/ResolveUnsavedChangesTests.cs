namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class ResolveUnsavedChangesTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    private readonly ResolveUnsavedChanges _resolve = new(TestEditing.Save());

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    [Fact]
    public void DoesNotAskWithoutChanges() =>
        Assert.True(_resolve.Execute(new EditorState(), ask: () => throw new InvalidOperationException("asked")));

    [Theory]
    [InlineData(UnsavedChoice.Save, true, true)]
    [InlineData(UnsavedChoice.Discard, true, false)]
    [InlineData(UnsavedChoice.Cancel, false, false)]
    public void DoesWhatIsChosen(UnsavedChoice choice, bool proceed, bool saved)
    {
        var path = Path.Combine(_folder, path2: "world_generation.json");
        var state = new EditorState
        {
            ConfigPath = path,
            RegionsPath = Path.Combine(_folder, path2: "regions.json"),
            BeaconsPath = Path.Combine(_folder, path2: "beacons.json"),
            Settings = TestWorlds.Settings(),
            Dirty = true,
        };

        Assert.Equal(expected: proceed, actual: _resolve.Execute(state, ask: () => choice));
        Assert.Equal(expected: saved, actual: File.Exists(path));
    }
}
