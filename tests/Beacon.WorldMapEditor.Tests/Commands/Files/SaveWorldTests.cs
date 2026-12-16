namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class SaveWorldTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private EditorState State() => TestEditing.Unsaved(_folder);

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
    public void WritesTheBeacons()
    {
        var state = State();
        state.Beacons.Add(new TileCoordinate(X: 3, Y: -4));

        TestEditing.Save().Execute(state);

        Assert.Equal(
            expected: state.Beacons,
            actual: new ParseWorldBeacons().Execute(File.ReadAllText(state.BeaconsPath))
        );
    }

    [Fact]
    public void StaysDirtyWhenTheBeaconsCannotBeWritten()
    {
        var state = State();
        // A folder where the file should be.
        Directory.CreateDirectory(state.BeaconsPath);

        Assert.ThrowsAny<Exception>(() => TestEditing.Save().Execute(state));

        Assert.True(state.Dirty);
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
