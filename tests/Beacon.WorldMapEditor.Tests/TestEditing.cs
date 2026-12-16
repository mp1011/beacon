namespace Beacon.WorldMapEditor.Tests;

/// <summary>Editor states and Commands built for the editing tests.</summary>
internal static class TestEditing
{
    public static GenerateWorld GenerateWorld(WorldImages images) => new(
        generateSurface: new GenerateWorldSurface(new DrawMountains()),
        generateTiles: new GenerateWorldTiles(),
        renderOverview: new RenderWorldOverview(),
        images
    );

    /// <summary>A clean state showing the test settings' world.</summary>
    public static EditorState State(WorldImages images)
    {
        var state = new EditorState();
        GenerateWorld(images).Execute(state, TestWorlds.Settings());
        return state;
    }

    /// <summary>One screen pixel a tile (by default) with tile (0,0) at the screen's, so both read the same.</summary>
    public static WorldView View(double scale = 1) => new() { Scale = scale, Fitted = false };

    public static WorldRegion Region(string name, int x, int y, int width = 20, int height = 20) =>
        new(Name: name, Bounds: new Rectangle(x, y, width, height));

    /// <summary>A clean state showing the test settings' world, holding these regions.</summary>
    public static EditorState Regions(WorldImages images, params WorldRegion[] regions)
    {
        var state = State(images);
        state.Regions.AddRange(regions);
        return state;
    }

    public static BeginRegionDrag BeginDrag() => new(new FindRegionHandle(), new SelectWorldRegion());

    public static ContinueRegionDrag ContinueDrag() => new(new CheckWorldRegionPlacement());

    public static AddWorldRegion Add() => new(
        checkName: new CheckWorldRegionName(),
        checkPlacement: new CheckWorldRegionPlacement()
    );

    public static ParseWorldRegions ParseRegions() =>
        new(
        checkName: new CheckWorldRegionName(),
        checkPlacement: new CheckWorldRegionPlacement()
    );

    public static SaveWorld Save() => new(
        saveRegions: new SaveWorldRegions(new FormatWorldRegions()),
        saveSettings: new SaveWorldGenerationSettings(new FormatWorldGenerationSettings()),
        export: Export()
    );

    public static ExportRegionTileMaps Export() => new(new WriteRegionTileMap());

    public static SettingField Field(string name) => SettingFields.All.Single(field => field.Name == name);
}
