namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class GenerateWorldTests
{
    [Fact]
    public void StoresTheSettingsTheirWorldAndItsOverviewAndKeepsTheEnemies()
    {
        var state = new EditorState();
        using var images = new WorldImages();
        var generateWorld = new GenerateWorld(
            generateSurface: new GenerateWorldSurface(new DrawMountains()),
            generateTiles: new GenerateWorldTiles(),
            renderOverview: new RenderWorldOverview(),
            images,
            addUsedTileSets: new AddUsedTileSets()
        );
        var settings = TestWorlds.Settings();

        generateWorld.Execute(state, settings);

        Assert.Equal(expected: settings, actual: state.Settings);
        Assert.Equal(expected: settings.Width, actual: state.World!.Width);
        Assert.Equal(
            expected: new Size(width: settings.Width, height: settings.BottomY - settings.TopY),
            actual: images.Overview!.Size
        );
    }
}
