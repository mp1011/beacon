namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldTests : IDisposable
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

    [Fact]
    public void WritesBothFilesAndClearsDirty()
    {
        var state = State();

        TestEditing.Save().Execute(state);

        Assert.Equal(
            expected: state.Regions,
            actual: TestEditing.ParseRegions().Execute(File.ReadAllText(state.RegionsPath))
        );
        Assert.True(File.Exists(state.ConfigPath));
        Assert.False(state.Dirty);
    }

    [Fact]
    public void StaysDirtyWhenTheRegionsCannotBeWritten()
    {
        var state = State();
        // A folder where the file should be.
        Directory.CreateDirectory(state.RegionsPath);

        Assert.ThrowsAny<Exception>(() => TestEditing.Save().Execute(state));

        Assert.True(state.Dirty);
    }

    [Fact]
    public void WritesARegionFileForEachRegion()
    {
        var state = State();
        state.World = TestWorlds.Empty(width: 40, height: 40);

        var (written, removed) = TestEditing.Save().Execute(state);

        Assert.Equal(expected: (1, 0), actual: (written, removed));
        Assert.True(File.Exists(Path.Combine(_folder, path2: "World", path3: "Regions", path4: "a.region")));
        Assert.False(state.Dirty);
    }

    /// <summary>Even a state with no changes is unsaved once its region files cannot be made to match.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsDirtyWhenARegionFileCannotBeWritten(bool dirty)
    {
        var state = State();
        state.Dirty = dirty;
        state.World = TestWorlds.Empty(width: 40, height: 40);
        // A folder where the file should be.
        var path = Path.Combine(_folder, path2: "World", path3: "Regions", path4: "a.region");
        Directory.CreateDirectory(path);

        var error = Assert.Throws<IOException>(() => TestEditing.Save().Execute(state));

        Assert.Contains(expectedSubstring: path, actualString: error.Message);
        Assert.True(state.Dirty);
    }
}
