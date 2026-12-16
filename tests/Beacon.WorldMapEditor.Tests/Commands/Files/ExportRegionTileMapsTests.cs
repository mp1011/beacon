namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class ExportRegionTileMapsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private static WorldTiles World()
    {
        using var images = new WorldImages();
        return TestEditing.State(images).World!;
    }

    private string PathOf(string file) => Path.Combine(_folder, file);

    private IEnumerable<string?> Files() => Directory.GetFiles(_folder).Select(Path.GetFileName).Order();

    private TileRegion Read(string name) =>
        new ReadRegionTileMap().Execute(File.ReadAllBytes(PathOf($"{name}.region")));

    [Fact]
    public void WritesEachRegionsTilesOfTheWorld()
    {
        var world = World();
        WorldRegion[] regions =
        [
            TestEditing.Region(name: "high", x: 0, y: -90),
            TestEditing.Region(name: "low", x: 100, y: 10, width: 30, height: 16),
        ];

        var result = TestEditing.Export().Execute(regions, world, _folder);

        Assert.Equal(expected: (2, 0), actual: result);
        Assert.Equal(expected: ["high.region", "low.region"], actual: Files());
        foreach (var region in regions)
        {
            var map = Read(region.Name);
            Assert.Equal(expected: region.Bounds.Location, actual: new Point(map.Origin.X, map.Origin.Y));
            for (var x = 0; x < region.Bounds.Width; x++)
            {
                for (var y = 0; y < region.Bounds.Height; y++)
                {
                    Assert.Equal(
                        expected: world.At(x: region.Bounds.X + x, y: region.Bounds.Y + y),
                        actual: map.Tiles[x, y]
                    );
                }
            }
        }
    }

    [Fact]
    public void WritesEmptyOutsideTheWorld()
    {
        var tiles = new int[20, 20];
        for (var x = 0; x < 20; x++)
        {
            for (var y = 0; y < 20; y++)
            {
                tiles[x, y] = WorldTiles.Ground;
            }
        }

        // The world is x 0..19 and y -10..9; the region overhangs every side of it.
        TestEditing.Export().Execute(
            regions: [TestEditing.Region(name: "a", x: -2, y: -12, width: 24, height: 24)],
            world: new WorldTiles(TopY: -10, tiles),
            _folder
        );

        var map = Read("a");
        for (var x = 0; x < 24; x++)
        {
            for (var y = 0; y < 24; y++)
            {
                var inside = x is >= 2 and < 22 && y is >= 2 and < 22;
                Assert.Equal(expected: inside ? WorldTiles.Ground : WorldTiles.Empty, actual: map.Tiles[x, y]);
            }
        }
    }

    [Fact]
    public void RemovesStaleRegionFilesAndKeepsOthers()
    {
        File.WriteAllText(PathOf("old.region"), contents: "");
        File.WriteAllText(PathOf("notes.txt"), contents: "");
        File.WriteAllText(PathOf("old.region.bak"), contents: "");

        var result = TestEditing.Export().Execute(regions: [], world: World(), _folder);

        Assert.Equal(expected: (0, 1), actual: result);
        Assert.Equal(expected: ["notes.txt", "old.region.bak"], actual: Files());
    }

    [Fact]
    public void ReplacesTheFileOfARenamedRegion()
    {
        var world = World();
        var export = TestEditing.Export();
        export.Execute(regions: [TestEditing.Region(name: "before", x: 0, y: 0)], world, _folder);

        var result = export.Execute(regions: [TestEditing.Region(name: "after", x: 0, y: 0)], world, _folder);

        Assert.Equal(expected: (1, 1), actual: result);
        Assert.Equal(expected: ["after.region"], actual: Files());
    }

    [Theory]
    [InlineData("a.region")] // being overwritten
    [InlineData("old.region")] // being removed
    public void NamesALockedFileAndLeavesItWhole(string file)
    {
        File.WriteAllText(PathOf(file), contents: "before");
        using (File.Open(PathOf(file), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var error = Assert.Throws<IOException>(
                () => TestEditing.Export().Execute(
                    regions: [TestEditing.Region(name: "a", x: 0, y: 0)],
                    world: World(),
                    _folder
                )
            );

            Assert.Contains(expectedSubstring: PathOf(file), actualString: error.Message);
        }

        Assert.Equal(expected: "before", actual: File.ReadAllText(PathOf(file)));
        Assert.DoesNotContain(collection: Files(), filter: name => Path.GetExtension(name) == ".tmp");
    }
}
