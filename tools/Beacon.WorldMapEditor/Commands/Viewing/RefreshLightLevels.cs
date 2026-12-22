namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Brings View Light Levels mode up to date with the world and the checked Beacons: lights them and renders
/// <see cref="WorldImages.LightLevels"/> again.
/// </summary>
public sealed class RefreshLightLevels(LightEditorBeacons lightBeacons, RenderLightLevels render, WorldImages images)
{
    public void Execute(EditorState state)
    {
        if (state.World is null)
        {
            return;
        }

        lightBeacons.Execute(state);
        var old = images.LightLevels;
        images.LightLevels = render.Execute(state);
        old?.Dispose();
    }
}
