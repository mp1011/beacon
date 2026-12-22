namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Lights the checked Beacons (<see cref="EditorState.LitBeacons"/> that are Beacons) into the <see cref="LightMap"/>,
/// tracing and spreading each as the game's baker does. A Beacon whose solid window has not changed since it was last
/// traced keeps that light.
/// </summary>
[ExceedsDependencyLimit("Builds each Beacon's solid window, traces and spreads it, and keeps it for the next time.")]
public sealed class LightEditorBeacons(
    BuildEditorSolidWindow buildSolidWindow,
    TraceLightWindow traceLightWindow,
    SpreadLightWindow spreadLightWindow,
    LightMap lightMap,
    EditorBeaconLight traced)
{
    public void Execute(EditorState state)
    {
        var windows = new List<LightWindow>();
        foreach (var beacon in state.Beacons.Distinct().Where(state.LitBeacons.Contains))
        {
            var solid = buildSolidWindow.Execute(
                state,
                origin: LightWindow.OriginAround(beacon),
                size: LightWindow.BeaconSize
            );
            var known = traced.Traced.TryGetValue(key: beacon, value: out var light);
            if (!known || !light!.Solid.AsSpan().SequenceEqual(solid))
            {
                var window = spreadLightWindow.Execute(traceLightWindow.Execute(beacon, solid), solid);
                light = new TracedBeaconLight(solid, window);
                traced.Traced[beacon] = light;
            }

            windows.Add(light.Window);
        }

        lightMap.Windows = windows;
    }
}
