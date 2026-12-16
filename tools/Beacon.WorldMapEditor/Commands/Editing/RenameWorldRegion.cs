namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Renames the selected region, keeping its place. Returns why not, if the name cannot be used.</summary>
public sealed class RenameWorldRegion(CheckWorldRegionName checkName)
{
    public string? Execute(EditorState state, string name)
    {
        var index = state.SelectedRegion;
        if (index < 0 || index >= state.Regions.Count)
        {
            return null;
        }

        var trimmed = name.Trim();
        var error = checkName.Execute(state.Regions, name: trimmed, index);
        if (error is null && trimmed != state.Regions[index].Name)
        {
            state.Regions[index] = state.Regions[index] with { Name = trimmed };
            state.Dirty = true;
        }

        return error;
    }
}
