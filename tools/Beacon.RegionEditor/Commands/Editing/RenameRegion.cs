namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>Renames the selected region, keeping its place. Returns why not, if the name cannot be used.</summary>
public sealed class RenameRegion(CheckRegionName checkRegionName)
{
    public string? Execute(EditorState state, string name)
    {
        if (state.Selected is not { } selected)
        {
            return null;
        }

        var trimmed = name.Trim();
        var error = checkRegionName.Execute(state.Document, name: trimmed, state.SelectedIndex);
        if (error is null && trimmed != selected.Name)
        {
            state.Document.Regions[state.SelectedIndex] = selected with { Name = trimmed };
            state.Dirty = true;
        }

        return error;
    }
}
