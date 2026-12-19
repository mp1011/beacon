namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class ReadRegionTileMapsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _folder, recursive: true);

    private static ReadRegionTileMaps Read() => new(new ReadRegionTileMap());

    [Fact]
    public void ReadsTheFilesOfTheRegionsThatHaveOne()
    {
        var saved = TestEditing.Region(name: "a", x: 2, y: 3);
        var bytes = new WriteRegionTileMap().Execute(
            saved.Bounds,
            sheets: [TileSheet.DefaultName],
            tileAt: (_, _) => WorldTiles.Ground
        );
        File.WriteAllBytes(path: Path.Combine(_folder, path2: "a.region"), bytes);

        var maps = Read().Execute(regions: [saved, TestEditing.Region(name: "b", x: 40, y: 0)], _folder);

        var map = Assert.Single(maps);
        Assert.Equal(expected: new TileCoordinate(X: 2, Y: 3), actual: map.Origin);
    }

    [Fact]
    public void RefusesABrokenFileNamingIt()
    {
        var path = Path.Combine(_folder, path2: "a.region");
        File.WriteAllText(path, contents: "not a tile map");

        var error = Assert.Throws<FormatException>(
            () => Read().Execute(regions: [TestEditing.Region(name: "a", x: 0, y: 0)], _folder)
        );

        Assert.Contains(expectedSubstring: path, actualString: error.Message);
    }
}
