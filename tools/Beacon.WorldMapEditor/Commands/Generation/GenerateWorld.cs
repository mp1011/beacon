namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>Generates the world from settings and renders its overview, replacing the current one.</summary>
public sealed class GenerateWorld(
    GenerateWorldSurface generateSurface,
    GenerateWorldTiles generateTiles,
    RenderWorldOverview renderOverview,
    WorldImages images)
{
    public void Execute(EditorState state, WorldGenerationSettings settings)
    {
        var world = generateTiles.Execute(settings, surface: generateSurface.Execute(settings));
        var overview = renderOverview.Execute(world);

        images.Overview?.Dispose();
        images.Overview = overview;
        state.Settings = settings;
        state.World = world;
        // The drawn tiles were in the world just replaced.
        state.Painted.Clear();
    }
}
