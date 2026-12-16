namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class OpenWorldTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _content, recursive: true);

    private static OpenWorld Open(WorldImages images) => new(
        parseSettings: new ParseWorldGenerationSettings(new ValidateWorldGenerationSettings()),
        generateWorld: TestEditing.GenerateWorld(images),
        images,
        TestEditing.ParseRegions()
    );

    /// <summary>Writes the files the editor opens, with no regions file unless given one.</summary>
    private void WriteContent(string? regions)
    {
        var config = Directory.CreateDirectory(Path.Combine(_content, path2: "Config")).FullName;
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

        Open(images).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: count, actual: state.Regions.Count);
        Assert.Equal(
            expected: Path.Combine(_content, path2: "World", path3: "regions.json"),
            actual: state.RegionsPath
        );
        Assert.False(state.Dirty);
    }

    [Fact]
    public void RefusesABrokenRegionsFileNamingItAndLoadsNothing()
    {
        WriteContent("""{ "regions": { "a": "0,0,20,20", "b": "0,0,20,20" } }""");
        var state = new EditorState();
        using var images = new WorldImages();

        var error = Assert.Throws<FormatException>(() => Open(images).Execute(state, contentDirectory: _content));

        Assert.Contains(expectedSubstring: "regions.json", actualString: error.Message);
        Assert.Empty(state.Regions);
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
        var sheetPath = Path.Combine(_content, "tiles.pixels.png");
        using (var sheet = new Bitmap(width: 128, height: 32))
        {
            sheet.Save(filename: sheetPath, format: ImageFormat.Png);
        }

        var state = new EditorState();
        using var images = new WorldImages();
        var openWorld = new OpenWorld(
            parseSettings: new ParseWorldGenerationSettings(new ValidateWorldGenerationSettings()),
            generateWorld: new GenerateWorld(
                generateSurface: new GenerateWorldSurface(new DrawMountains()),
                generateTiles: new GenerateWorldTiles(),
                renderOverview: new RenderWorldOverview(),
                images
            ),
            images,
            TestEditing.ParseRegions()
        );

        openWorld.Execute(state, contentDirectory: _content);

        Assert.Equal(expected: TestWorlds.Settings(), actual: state.Settings);
        Assert.Equal(expected: Path.Combine(config, path2: "world_generation.json"), actual: state.ConfigPath);
        Assert.False(state.Dirty);
        Assert.Equal(expected: new Size(width: 128, height: 32), actual: images.TileSheet!.Size);
        // The sheet must not stay locked, so that it can be redrawn while the editor is open.
        File.Delete(sheetPath);
    }
}
