namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class ExportSecondaryRegionsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private static WorldRegion Region(string name, int x, SecondaryLayer layer) =>
        new(Name: name, Bounds: new Rectangle(x: x, y: -5, width: 20, height: 20), Layer: layer);

    private string RegionsFolder => Path.Combine(_folder, path2: "World", path3: "Regions");

    private static ExportSecondaryRegions Export() => new(new WriteSecondaryRegion());

    private static ReadSecondaryRegions Read() => new(new ReadSecondaryRegion());

    [Fact]
    public void SavedRegionsComeBackIdentical()
    {
        var state = TestEditing.Unsaved(_folder);
        state.World = TestWorlds.Empty(width: 40, height: 40);
        state.SecondaryRegions.Add(Region(name: "far", x: 0, layer: new SecondaryLayer(Order: -3, ParallaxX: 0.25)));
        state.SecondaryRegions.Add(Region(name: "near", x: 5, layer: new SecondaryLayer(Order: 2, RepeatX: true)));
        state.SecondaryTiles["far"] = new Dictionary<TileCoordinate, int> { [new TileCoordinate(X: 3, Y: 0)] = 4 };

        var (written, removed) = TestEditing.Save().Execute(state);

        Assert.Equal(expected: (3, 0), actual: (written, removed));
        var read = Read().Execute(RegionsFolder);
        Assert.Equal(expected: state.SecondaryRegions, actual: read.Select(file => file.Region));
        Assert.Equal(expected: new TileCoordinate(X: 3, Y: 0), actual: read[0].TileOrigin);
        Assert.Equal(expected: 4, actual: read[0].Tiles[0, 0]);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void AMaskSurvivesSavingAndARegionWithoutOneStoresNone()
    {
        var state = TestEditing.Unsaved(_folder);
        state.World = TestWorlds.Empty(width: 40, height: 40);
        state.SecondaryRegions.Add(Region(name: "house", x: 0, layer: new SecondaryLayer()));
        state.SecondaryRegions.Add(Region(name: "yard", x: 0, layer: new SecondaryLayer()));
        state.SecondaryMasks["house"] = [new TileCoordinate(X: 3, Y: 0), new TileCoordinate(X: 19, Y: 14)];

        TestEditing.Save().Execute(state);

        var read = Read().Execute(RegionsFolder);
        var house = read.Single(file => file.Region.Name == "house");
        Assert.Contains(expected: new TileCoordinate(X: 3, Y: 0), collection: house.Mask!);
        Assert.Contains(expected: new TileCoordinate(X: 19, Y: 14), collection: house.Mask!);
        Assert.Equal(expected: 2, actual: house.Mask!.Count);
        Assert.Null(read.Single(file => file.Region.Name == "yard").Mask);
    }

    [Fact]
    public void ARegionOfTheLargestSizeSavesOnlyWhatIsPainted()
    {
        const int size = CheckWorldRegionPlacement.MaxSecondarySize;
        var bounds = new Rectangle(x: 0, y: 0, width: size, height: size);
        var painted = new TileCoordinate(X: size - 1, Y: size - 1);

        Export().Execute(
            regions: [new WorldRegion(Name: "sky", Bounds: bounds, Layer: new SecondaryLayer())],
            tiles: new Dictionary<string, Dictionary<TileCoordinate, int>> { ["sky"] = new() { [painted] = 4 } },
            RegionsFolder
        );

        var read = Assert.Single(Read().Execute(RegionsFolder));
        Assert.Equal(expected: bounds, actual: read.Region.Bounds);
        Assert.Equal(expected: painted, actual: read.TileOrigin);
        Assert.True(new FileInfo(Path.Combine(RegionsFolder, "sky.secondary")).Length < 100);
    }

    [Fact]
    public void FilesOfDeletedOrRenamedRegionsAreRemoved()
    {
        var regions = new[] { Region(name: "old", x: 0, layer: new SecondaryLayer()) };
        var tiles = new Dictionary<string, Dictionary<TileCoordinate, int>>();
        Export().Execute(regions: regions, tiles, RegionsFolder);
        File.WriteAllText(path: Path.Combine(RegionsFolder, "keep.txt"), contents: "x");

        var renamed = new[] { regions[0] with { Name = "new" } };
        var (written, removed) = Export().Execute(regions: renamed, tiles, RegionsFolder);

        Assert.Equal(expected: (1, 1), actual: (written, removed));
        Assert.False(File.Exists(Path.Combine(RegionsFolder, "old.secondary")));
        Assert.True(File.Exists(Path.Combine(RegionsFolder, "new.secondary")));
        Assert.True(File.Exists(Path.Combine(RegionsFolder, "keep.txt")));
        Assert.Empty(Directory.GetFiles(path: RegionsFolder, searchPattern: "*.tmp"));
    }
}
