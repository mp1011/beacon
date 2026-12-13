namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>Adds a region at the end of the sheet and selects it. Returns why not, if the name cannot be used.</summary>
public sealed class AddRegion(CheckRegionName checkRegionName)
{
    public string? Execute(EditorState state, string name, PixelRect rect)
    {
        var trimmed = name.Trim();
        var error = checkRegionName.Execute(state.Document, name: trimmed, index: -1);
        if (error is null)
        {
            state.Document.Regions.Add(new NamedRegion(Name: trimmed, rect));
            state.SelectedIndex = state.Document.Regions.Count - 1;
            state.Dirty = true;
        }

        return error;
    }
}
