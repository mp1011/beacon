namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class OpenWorldTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _content, recursive: true);

    /// <summary>Writes a Beacon sheet whose idle frame is 10 by 12, unlike its glowing one.</summary>
    private void WriteBeaconArt()
    {
        const string json = """
            { "animations": {
                "glowing": { "cells": [[ { "region": "0,0,1,1", "hitbox": "0,0,1,1", "origin": "0,0" } ]] },
                "idle": { "cells": [[ { "region": "2,3,10,12", "hitbox": "0,0,10,12", "origin": "4,5" } ]] }
            } }
            """;
        File.WriteAllText(path: Path.Combine(_content, path2: "beacon.pixels.json"), contents: json);
        using var sheet = new Bitmap(width: 16, height: 16);
        sheet.Save(filename: Path.Combine(_content, path2: "beacon.pixels.png"), format: ImageFormat.Png);
    }

    /// <summary>Writes a tile sheet description of one solid tile and one platform.</summary>
    private void WriteTileSheet() => File.WriteAllText(
        path: Path.Combine(_content, path2: "tiles.pixels.json"),
        contents: """{ "AA": { "type": "solid" }, "AB": { "type": "platform" } }"""
    );

    /// <summary>Writes the files the editor opens, with no regions file unless given one.</summary>
    private void WriteContent(string? regions, string? beacons = null)
    {
        var config = Directory.CreateDirectory(Path.Combine(_content, path2: "Config")).FullName;
        File.WriteAllText(path: Path.Combine(config, "dark_level_bands.json"), contents: TestEditing.BandsJson());
        WriteBeaconArt();
        WriteTileSheet();
        if (beacons is not null)
        {
            var folder = Directory.CreateDirectory(Path.Combine(_content, path2: "World")).FullName;
            File.WriteAllText(path: Path.Combine(folder, "beacons.json"), contents: beacons);
        }

        File.WriteAllText(
            path: Path.Combine(config, "world_generation.json"),
            contents: new FormatWorldGenerationSettings().Execute(TestWorlds.Settings())
        );
        using var sheet = new Bitmap(width: 128, height: 32);
        sheet.Save(filename: Path.Combine(_content, path2: "tiles.pixels.png"), format: ImageFormat.Png);
        if (regions is not null)
        {
            var world = Directory.CreateDirectory(Path.Combine(_content, path2: "World")).FullName;
            File.WriteAllText(path: Path.Combine(world, "regions.json"), contents: regions);
        }
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("""{ "regions": { "a": "0,0,20,20" } }""", 1)]
    public void LoadsTheRegionsIfThereAreAny(string? regions, int count)
    {
        WriteContent(regions);
        var state = new EditorState();
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: count, actual: state.Regions.Count);
        Assert.Equal(
            expected: Path.Combine(_content, path2: "World", path3: "regions.json"),
            actual: state.RegionsPath
        );
        Assert.False(state.Dirty);
    }

    [Fact]
    public void RestoresTheSecondaryRegionsWithTheirLayersAndRefusesABrokenFile()
    {
        WriteContent(regions: null);
        var folder = Directory.CreateDirectory(Path.Combine(_content, path2: "World", path3: "Regions")).FullName;
        var layer = new SecondaryLayer(Order: 4, ParallaxX: 0.5, ParallaxY: 2, RepeatX: false, RepeatY: true);
        var bounds = new Rectangle(x: 3, y: -20, width: 30, height: 16);
        var region = new WorldRegion(Name: "sky", Bounds: bounds, Layer: layer);
        File.WriteAllBytes(
            path: Path.Combine(folder, "sky.secondary"),
            bytes: new WriteSecondaryRegion().Execute(region, sheets: ["tiles"], tileAt: (_, _) => 0)
        );
        var state = new EditorState();
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: [region], actual: state.SecondaryRegions);
        Assert.False(state.Dirty);

        File.WriteAllBytes(path: Path.Combine(folder, "sky.secondary"), bytes: [1, 2]);
        var error = Assert.Throws<FormatException>(
            () => TestEditing.Open(images).Execute(new EditorState(), contentDirectory: _content)
        );
        Assert.Contains(expectedSubstring: "sky.secondary", actualString: error.Message);
    }

    [Fact]
    public void RefusesABrokenRegionsFileNamingItAndLoadsNothing()
    {
        WriteContent("""{ "regions": { "a": "0,0,20,20", "b": "0,0,20,20" } }""");
        var state = new EditorState();
        using var images = new WorldImages();

        var error = Assert.Throws<FormatException>(
            () => TestEditing.Open(images).Execute(state, contentDirectory: _content)
        );

        Assert.Contains(expectedSubstring: "regions.json", actualString: error.Message);
        Assert.Empty(state.Regions);
        Assert.Null(state.World);
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("""{ "beacons": [ "3,-4", "10,5" ] }""", 2)]
    public void LoadsTheBeaconsIfThereAreAnyAndTheDarkLevelBands(string? beacons, int count)
    {
        WriteContent(regions: null, beacons);
        var state = new EditorState();
        state.Beacons.Add(new TileCoordinate(X: 1, Y: 1));
        state.DarkBandsEdited = true;
        var bands = new DarkLevelBands();
        using var images = new WorldImages();

        TestEditing.Open(images, bands).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: count, actual: state.Beacons.Count);
        Assert.Equal(
            expected: Path.Combine(_content, path2: "World", path3: "beacons.json"),
            actual: state.BeaconsPath
        );
        Assert.Equal(expected: DarkLevelBands.BandCount, actual: bands.Bands.Count);
        Assert.Equal(
            expected: Path.Combine(_content, path2: "Config", path3: "dark_level_bands.json"),
            actual: state.DarkBandsPath
        );
        Assert.False(state.DarkBandsEdited);
    }

    [Theory]
    [InlineData("""{ "beacons": [ "3,-4", "10,5" ] }""", true)]
    [InlineData("""{ "beacons": [ ] }""", false)]
    public void LightsOnlyTheStartBeaconForViewLightLevels(string beacons, bool any)
    {
        WriteContent(regions: null, beacons);
        var state = new EditorState();
        state.LitBeacons.Add(new TileCoordinate(X: 1, Y: 1));
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: any ? [new TileCoordinate(X: 3, Y: -4)] : [], actual: state.LitBeacons);
    }

    [Fact]
    public void ReadsTheLightSpreadTuningIfThereIsOne()
    {
        WriteContent(regions: null);
        File.WriteAllText(
            path: Path.Combine(_content, path2: "Config", path3: "light_spread.json"),
            contents: """{ "absorption": 0.25, "distanceScale": 3, "tolerance": 0.5, "maxIterations": 7 }"""
        );
        var tuning = new LightSpreadTuning();
        using var images = new WorldImages();

        TestEditing.Open(images, new TileMap(), tuning: tuning).Execute(new EditorState(), contentDirectory: _content);

        Assert.Equal(expected: 0.25f, actual: tuning.Absorption);
        Assert.Equal(expected: 7, actual: tuning.MaxIterations);
    }

    [Fact]
    public void RefusesABrokenBeaconsFileNamingIt()
    {
        WriteContent(regions: null, beacons: """{ "beacons": [ "3" ] }""");
        var state = new EditorState();
        using var images = new WorldImages();

        var error = Assert.Throws<FormatException>(
            () => TestEditing.Open(images).Execute(state, contentDirectory: _content)
        );

        Assert.Contains(expectedSubstring: "beacons.json", actualString: error.Message);
        Assert.Null(state.World);
    }

    [Fact]
    public void GeneratesFromTheConfigAndLoadsTheTileSheet()
    {
        var config = Directory.CreateDirectory(Path.Combine(_content, path2: "Config")).FullName;
        File.WriteAllText(
            path: Path.Combine(config, "world_generation.json"),
            contents: JsonSerializer.Serialize(
                value: TestWorlds.Settings(),
                options: new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
            )
        );
        File.WriteAllText(path: Path.Combine(config, "dark_level_bands.json"), contents: TestEditing.BandsJson());
        WriteBeaconArt();
        WriteTileSheet();
        var sheetPath = Path.Combine(_content, "tiles.pixels.png");
        using (var sheet = new Bitmap(width: 128, height: 32))
        {
            sheet.Save(filename: sheetPath, format: ImageFormat.Png);
        }

        var state = new EditorState();
        using var images = new WorldImages();
        var openWorld = TestEditing.Open(images);

        openWorld.Execute(state, contentDirectory: _content);

        Assert.Equal(expected: TestWorlds.Settings(), actual: state.Settings);
        Assert.Equal(expected: Path.Combine(config, path2: "world_generation.json"), actual: state.ConfigPath);
        Assert.False(state.Dirty);
        Assert.Equal(expected: new Size(width: 128, height: 32), actual: images.TileSheet!.Size);
        Assert.Equal(expected: TileType.Platform, actual: state.TileSheet!.Types[2]);
        // The sheet must not stay locked, so that it can be redrawn while the editor is open.
        File.Delete(sheetPath);
    }

    [Fact]
    public void LoadsTheIdleBeaconArtAndSelectsNoBeacon()
    {
        WriteContent(regions: null);
        var state = new EditorState { SelectedBeacon = 2 };
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: new Size(width: 16, height: 16), actual: images.BeaconSheet!.Size);
        Assert.Equal(expected: new PixelRect(X: 2, Y: 3, Width: 10, Height: 12), actual: images.BeaconFrame!.Region);
        Assert.Equal(expected: -1, actual: state.SelectedBeacon);
        File.Delete(Path.Combine(_content, path2: "beacon.pixels.png"));
    }

    [Fact]
    public void ShowsTheTilesDrawnBeforeTheLastSave()
    {
        WriteContent("""{ "regions": { "a": "0,-100,20,20" } }""");
        using var images = new WorldImages();
        var state = new EditorState();
        TestEditing.Open(images).Execute(state, contentDirectory: _content);
        var tile = new TileCoordinate(X: 5, Y: -100);
        TestEditing.SetTile(images).Execute(state, tile, id: WorldTiles.Ground);
        TestEditing.Save().Execute(state);

        var reopened = new EditorState();
        TestEditing.Open(images).Execute(state: reopened, contentDirectory: _content);

        Assert.Equal(expected: WorldTiles.Ground, actual: reopened.World!.At(x: 5, y: -100));
        Assert.Equal(expected: [tile], actual: reopened.Painted.Keys);
        Assert.False(reopened.Dirty);
    }

    [Fact]
    public void SecondaryTilesSurviveSavingAndReopening()
    {
        WriteContent("""{ "regions": { "a": "0,-100,20,20" } }""");
        using var images = new WorldImages();
        var state = new EditorState();
        TestEditing.Open(images).Execute(state, contentDirectory: _content);
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 30, y: -90, width: 10, height: 10),
                Layer: new SecondaryLayer()
            )
        );
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "empty",
                Bounds: new Rectangle(x: 30, y: -90, width: 4, height: 4),
                Layer: new SecondaryLayer()
            )
        );
        var set = new SetSecondaryTile();
        set.Execute(state, region: "sky", tile: new TileCoordinate(X: 33, Y: -85), id: 2);
        set.Execute(state, region: "sky", tile: new TileCoordinate(X: 38, Y: -82), id: 1);
        TestEditing.Save().Execute(state);

        var reopened = new EditorState();
        TestEditing.Open(images).Execute(state: reopened, contentDirectory: _content);

        Assert.Equal(expected: state.SecondaryTiles["sky"], actual: reopened.SecondaryTiles["sky"]);
        Assert.Empty(reopened.SecondaryTiles["empty"]);
    }

    /// <summary>Writes a tile set of its own beside the tiles, as Tile Maker does.</summary>
    private void WriteTileSet(string name)
    {
        File.WriteAllText(
            path: Path.Combine(_content, name + ".pixels.json"),
            contents: """{ "AA": { "type": "solid" }, "AB": { "type": "background" } }"""
        );
        using var sheet = new Bitmap(width: 32, height: 16);
        sheet.Save(filename: Path.Combine(_content, name + ".pixels.png"), format: ImageFormat.Png);
    }

    [Fact]
    public void RestoresTheListedTileSetsOfMainAndSecondaryRegionsAfterTheyAreSaved()
    {
        WriteContent("""{ "regions": { "a": "0,0,20,20" } }""");
        WriteTileSet("rock");
        WriteTileSet("temple");
        var folder = Path.Combine(_content, path2: "World", path3: "Regions");
        string[] catalog = ["tiles", "rock", "temple"];
        var main = new WorldRegion(
            Name: "a",
            Bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20),
            TileSets: ["temple", "tiles", "rock"]
        );
        var sky = new WorldRegion(
            Name: "sky",
            Bounds: new Rectangle(x: 3, y: -20, width: 30, height: 16),
            Layer: new SecondaryLayer(),
            TileSets: ["tiles", "temple"]
        );
        var rockTile = TileId.Pack(slot: 1, cell: 2);
        var world = new WorldTiles(TopY: -30, Tiles: new int[40, 60]);
        world.Tiles[5, 30] = rockTile;
        var skyTiles = new Dictionary<string, Dictionary<TileCoordinate, int>>
        {
            ["sky"] = new() { [new TileCoordinate(X: 4, Y: -19)] = TileId.Pack(slot: 2, cell: 1) },
        };
        TestEditing.Export().Execute(regions: [main], world, folder, catalog);
        new ExportSecondaryRegions(new WriteSecondaryRegion()).Execute(
            regions: [sky],
            tiles: skyTiles,
            folder,
            catalog: catalog
        );
        var state = new EditorState();
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: catalog, actual: state.TileSetNames);
        Assert.Equal(expected: ["temple", "tiles", "rock"], actual: state.Regions[0].Sets);
        Assert.Equal(expected: ["tiles", "temple"], actual: state.SecondaryRegions[0].Sets);
        Assert.Equal(expected: rockTile, actual: state.World!.At(x: 5, y: 0));
        Assert.Equal(expected: TileId.Pack(slot: 2, cell: 1), actual: state.SecondaryTiles["sky"].Values.Single());
        Assert.False(state.Dirty);
    }

    private static WorldRegion Listing(string name, int x, string[] sets) => new(
        Name: name,
        Bounds: new Rectangle(x, y: 0, width: 20, height: 20),
        TileSets: sets
    );

    [Fact]
    public void RestoresEveryTileWhateverTheOrderOfSetsInEachRegionAndAfterAnUnusedSetIsRemoved()
    {
        WriteContent("""{ "regions": { "a": "0,0,20,20", "b": "25,0,20,20" } }""");
        WriteTileSet("rock");
        WriteTileSet("temple");
        var folder = Path.Combine(_content, path2: "World", path3: "Regions");
        string[] catalog = ["tiles", "rock", "temple"];
        var a = Listing(name: "a", x: 0, sets: ["tiles", "rock", "temple"]);
        var b = Listing(name: "b", x: 25, sets: ["temple", "rock", "tiles"]);
        var rock = TileId.Pack(slot: 1, cell: 2);
        var temple = TileId.Pack(slot: 2, cell: 1);
        var world = new WorldTiles(TopY: -30, Tiles: new int[50, 60]);
        world.Tiles[5, 30] = rock;
        world.Tiles[6, 30] = temple;
        world.Tiles[30, 30] = rock;
        world.Tiles[31, 30] = temple;
        // The unused set listed before a used one is gone from a, so the file's slots no longer match the editor's.
        a = a with { TileSets = ["tiles", "temple"] };
        world.Tiles[5, 30] = temple;
        TestEditing.Export().Execute(regions: [a, b], world, folder, catalog);
        var state = new EditorState();
        using var images = new WorldImages();

        TestEditing.Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: temple, actual: state.World!.At(x: 5, y: 0));
        Assert.Equal(expected: temple, actual: state.World.At(x: 6, y: 0));
        Assert.Equal(expected: rock, actual: state.World.At(x: 30, y: 0));
        Assert.Equal(expected: temple, actual: state.World.At(x: 31, y: 0));
        Assert.Equal(expected: ["tiles", "temple"], actual: state.Regions[0].Sets);
        Assert.Equal(expected: ["temple", "rock", "tiles"], actual: state.Regions[1].Sets);
    }

    [Theory]
    [InlineData("a.region")]
    [InlineData("sky.secondary")]
    public void RefusesARegionFileThatListsAMissingTileSetNamingBoth(string file)
    {
        WriteContent("""{ "regions": { "a": "0,0,20,20" } }""");
        var folder = Directory.CreateDirectory(Path.Combine(_content, path2: "World", path3: "Regions")).FullName;
        var bounds = new Rectangle(x: 0, y: 0, width: 20, height: 20);
        File.WriteAllBytes(
            path: Path.Combine(folder, "a.region"),
            bytes: new WriteRegionTileMap().Execute(
                bounds,
                sheets: file == "a.region" ? ["tiles", "gone"] : ["tiles"],
                tileAt: (_, _) => 0
            )
        );
        File.WriteAllBytes(
            path: Path.Combine(folder, "sky.secondary"),
            bytes: new WriteSecondaryRegion().Execute(
                new WorldRegion(Name: "sky", Bounds: bounds, Layer: new SecondaryLayer()),
                sheets: file == "sky.secondary" ? ["gone"] : ["tiles"],
                tileAt: (_, _) => 0
            )
        );
        using var images = new WorldImages();

        var error = Assert.Throws<FormatException>(
            () => TestEditing.Open(images).Execute(new EditorState(), contentDirectory: _content)
        );

        Assert.Contains(expectedSubstring: file, actualString: error.Message);
        Assert.Contains(expectedSubstring: "gone", actualString: error.Message);
    }
}
