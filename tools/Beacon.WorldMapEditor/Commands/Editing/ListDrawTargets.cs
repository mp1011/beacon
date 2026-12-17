namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The places Tiles mode can draw into: <see cref="MainLayer"/> then each Secondary Region by name, in order. A target whose
/// region is gone reverts to the Main Layer. Never modifies the document.
/// </summary>
public sealed class ListDrawTargets
{
    public const string MainLayer = "Main Layer";

    public List<string> Execute(EditorState state)
    {
        if (state.DrawTarget is { } target && state.SecondaryRegions.All(region => region.Name != target))
        {
            state.DrawTarget = null;
        }

        return [MainLayer, .. state.SecondaryRegions.Select(region => region.Name)];
    }
}
