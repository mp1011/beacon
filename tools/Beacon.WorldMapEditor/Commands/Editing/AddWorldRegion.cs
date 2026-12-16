namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Adds a region at the end of the list and selects it. Returns why not, if it cannot be.</summary>
public sealed class AddWorldRegion(CheckWorldRegionName checkName, CheckWorldRegionPlacement checkPlacement)
{
    public string? Execute(EditorState state, string name, Rectangle bounds)
    {
        var trimmed = name.Trim();
        var error = checkName.Execute(state.Regions, name: trimmed, index: -1)
            ?? checkPlacement.Execute(state.Regions, bounds, index: -1);
        if (error is null)
        {
            state.Regions.Add(new WorldRegion(Name: trimmed, bounds));
            state.SelectedRegion = state.Regions.Count - 1;
            state.Dirty = true;
        }

        return error;
    }
}
