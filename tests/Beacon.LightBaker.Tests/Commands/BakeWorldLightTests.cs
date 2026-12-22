namespace Beacon.LightBaker.Tests.Commands;

/// <summary>Bakes a small saved world built in a temporary folder.</summary>
public sealed class BakeWorldLightTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddLightBaker().BuildServiceProvider();

    public BakeWorldLightTests()
    {
        Directory.CreateDirectory(Path.Combine(_content, path2: "World", path3: "Regions"));
        Directory.CreateDirectory(Path.Combine(_content, path2: "Config"));
        Write(
            name: "Config/light_spread.json",
            text: """{ "absorption": 0.01, "distanceScale": 10, "tolerance": 0.0001, "maxIterations": 200 }"""
        );
        Write(
            name: "Config/enemies.json",
            text: """
            { "types": [
              { "name": "orc", "kind": "orc", "stats": "o.json", "sheet": "o.json", "image": "o.png", "marker": "N", "colour": "000080" }
            ] }
            """
        );
        Write(name: "tiles.pixels.json", text: """{ "AH": { "type": "solid" } }""");
        Write(name: "World/regions.json", text: """{ "regions": { "home": "0,0,20,20" } }""");
        Write(name: "World/beacons.json", text: """{ "beacons": [ "5,5", "12,5" ] }""");
        WriteRegion(name: "home", x: 0);
    }

    /// <summary>A 20x20 region file at the given column, empty but for the given world tiles.</summary>
    private void WriteRegion(string name, int x, params Point[] solid) => File.WriteAllBytes(
        path: Path.Combine(_content, path2: "World", path3: $"Regions/{name}.region"),
        bytes: new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: x, y: 0, width: 20, height: 20),
            sheets: [TileSheet.DefaultName],
            tileAt: (tileX, tileY) => solid.Contains(new Point(tileX, tileY)) ? TileSheet.WallTile : 0
        )
    );

    public void Dispose()
    {
        _provider.Dispose();
        Directory.Delete(path: _content, recursive: true);
    }

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    private void Write(string name, string text) => File.WriteAllText(Path.Combine(_content, name), contents: text);

    [Fact]
    public void WritesACacheTheWorldAccepts()
    {
        var result = Get<BakeWorldLight>().Execute(_content);

        var bytes = File.ReadAllBytes(Path.Combine(_content, path2: "World", path3: "beacons.light"));
        Assert.Equal(expected: (0, 2, 0, true), actual: (result.Reused, result.Traced, result.Dropped, result.Written));
        Assert.Equal(expected: bytes.LongLength, actual: result.Bytes);
        Get<LoadLightCache>().Execute(bytes);
        Assert.Equal(expected: 2, actual: Get<LightCache>().Windows.Count);
    }

    private void WriteHomeWithEnemy(string type) => File.WriteAllBytes(
        path: Path.Combine(_content, path2: "World", path3: "Regions/home.region"),
        bytes: new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20),
            sheets: [TileSheet.DefaultName],
            tileAt: (_, _) => 0,
            enemies: [new EnemySpawn(type, Tile: new TileCoordinate(X: 3, Y: 3))]
        )
    );

    [Fact]
    public void BakesAWorldThatHoldsEnemies()
    {
        WriteHomeWithEnemy("orc");

        Assert.Equal(expected: 2, actual: Get<BakeWorldLight>().Execute(_content).Traced);
    }

    [Fact]
    public void AnUnknownEnemyTypeFailsNamingTheRegionFileAndTheType()
    {
        WriteHomeWithEnemy("ghost");

        var exception = Assert.Throws<FormatException>(() => Get<BakeWorldLight>().Execute(_content));

        Assert.Contains(expectedSubstring: "home.region", actualString: exception.Message);
        Assert.Contains(expectedSubstring: "'ghost'", actualString: exception.Message);
    }

    [Fact]
    public void ABrokenEnemyTypeFileFailsNamingIt()
    {
        Write(name: "Config/enemies.json", text: "{");

        var exception = Assert.Throws<FormatException>(() => Get<BakeWorldLight>().Execute(_content));

        Assert.Contains(expectedSubstring: "enemies.json", actualString: exception.Message);
    }

    [Fact]
    public void AnUnchangedWorldLeavesTheFileAlone()
    {
        var first = Get<BakeWorldLight>().Execute(_content);
        var bytes = File.ReadAllBytes(first.File);
        var written = new DateTime(year: 2000, month: 1, day: 1, hour: 0, minute: 0, second: 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path: first.File, lastWriteTimeUtc: written);

        var result = Get<BakeWorldLight>().Execute(_content);

        Assert.Equal(
            expected: (2, 0, 0, false),
            actual: (result.Reused, result.Traced, result.Dropped, result.Written)
        );
        Assert.Equal(expected: bytes, actual: File.ReadAllBytes(result.File));
        Assert.Equal(expected: written, actual: File.GetLastWriteTimeUtc(result.File));
    }

    [Fact]
    public void ARegionEditedInsideOneBeaconsWindowChangesOnlyItsEntry()
    {
        // The second Beacon stands in a region beyond the first one's window.
        var far = LightWindow.BeaconSize + 20;
        Write(
            name: "World/regions.json",
            text: $$"""{ "regions": { "home": "0,0,20,20", "away": "{{far}},0,20,20" } }"""
        );
        Write(name: "World/beacons.json", text: $$"""{ "beacons": [ "5,5", "{{far + 5}},5" ] }""");
        WriteRegion(name: "away", x: far);
        var file = Get<BakeWorldLight>().Execute(_content).File;
        var before = Get<ReadLightCache>().Execute(File.ReadAllBytes(file));

        WriteRegion(name: "away", x: far, new Point(x: far + 8, y: 5));
        var result = Get<BakeWorldLight>().Execute(_content);

        var after = Get<ReadLightCache>().Execute(File.ReadAllBytes(file));
        Assert.Equal(
            expected: (1, 1, 0, true),
            actual: (result.Reused, result.Traced, result.Dropped, result.Written)
        );
        Assert.Equal(expected: before[0].Key, actual: after[0].Key);
        Assert.Equal(expected: before[0].Window.PathLengths, actual: after[0].Window.PathLengths);
        Assert.NotEqual(expected: before[1].Key, actual: after[1].Key);
    }

    [Fact]
    public void ABeaconNoLongerInTheWorldIsDropped()
    {
        Get<BakeWorldLight>().Execute(_content);
        Write(name: "World/beacons.json", text: """{ "beacons": [ "5,5" ] }""");

        var result = Get<BakeWorldLight>().Execute(_content);

        Assert.Equal(expected: (1, 0, 1, true), actual: (result.Reused, result.Traced, result.Dropped, result.Written));
    }

    [Fact]
    public void ReplacesACacheItCannotReadAndLeavesNoTemporaryFile()
    {
        Write(name: "World/beacons.light", text: "old");

        var result = Get<BakeWorldLight>().Execute(_content);

        Assert.Equal(expected: result.Bytes, actual: new FileInfo(result.File).Length);
        Assert.Equal(
            expected: ["beacons.json", "beacons.light", "regions.json"],
            actual: Directory.GetFiles(Path.Combine(_content, path2: "World")).Select(Path.GetFileName).Order()
        );
    }

    /// <summary>The home region with a wall of cell AH of the "rock" set at (8, 5), the set at slot 1.</summary>
    private void WriteRockRegion() => File.WriteAllBytes(
        path: Path.Combine(_content, path2: "World", path3: "Regions/home.region"),
        bytes: new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20),
            sheets: [TileSheet.DefaultName, "rock"],
            tileAt: (x, y) => x == 8 && y == 5 ? TileId.Pack(slot: 1, cell: TileSheet.WallTile) : 0
        )
    );

    private byte[] BakedHome() => Get<BakeWorldLight>().Execute(_content) is var result
        ? File.ReadAllBytes(result.File)
        : [];

    [Fact]
    public void ASolidTileOfASecondSetChangesTheLightAndItsTypeChangeTracesAgain()
    {
        var plain = BakedHome();
        Write(name: "rock.pixels.json", text: """{ "AH": { "type": "solid" } }""");
        WriteRockRegion();

        var withRock = BakedHome();
        Write(name: "rock.pixels.json", text: """{ "AH": { "type": "background" } }""");
        var result = Get<BakeWorldLight>().Execute(_content);

        Assert.NotEqual(expected: plain, actual: withRock);
        Assert.True(result.Traced > 0);
        Assert.Equal(expected: plain, actual: File.ReadAllBytes(result.File));
    }

    [Fact]
    public void ASetThatIsUsedButMissingFailsNamingItAndKeepsTheOldCache()
    {
        var old = BakedHome();
        WriteRockRegion();

        var exception = Assert.Throws<FormatException>(() => Get<BakeWorldLight>().Execute(_content));

        Assert.Contains(expectedSubstring: "'rock'", actualString: exception.Message);
        Assert.Equal(
            expected: old,
            actual: File.ReadAllBytes(Path.Combine(_content, path2: "World", path3: "beacons.light"))
        );
    }
}
