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
    public void RefusesAnEnemyOfAnUnknownTypeNamingTheFileAndTheType()
    {
        var region = TestEditing.Region(name: "a", x: 2, y: 3);
        var path = Path.Combine(_folder, path2: "a.region");
        File.WriteAllBytes(
            path,
            bytes: new WriteRegionTileMap().Execute(
                region.Bounds,
                sheets: [TileSheet.DefaultName],
                tileAt: (_, _) => WorldTiles.Ground,
                enemies: [TestEditing.Enemy(type: "grub", x: 2, y: 3), TestEditing.Enemy(type: "ghost", x: 2, y: 3)]
            )
        );

        var error = Assert.Throws<FormatException>(
            () => Read().Execute(regions: [region], _folder, enemyTypes: ["grub", "moth"])
        );

        Assert.Contains(expectedSubstring: path, actualString: error.Message);
        Assert.Contains(expectedSubstring: "'ghost'", actualString: error.Message);
        Assert.Equal(
            expected: 2,
            actual: Read().Execute(regions: [region], _folder, enemyTypes: ["grub", "ghost"])[0].Enemies.Count
        );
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
