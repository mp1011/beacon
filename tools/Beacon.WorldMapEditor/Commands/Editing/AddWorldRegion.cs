namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Adds a region (in Secondary Regions mode, a Secondary Region, which may overlap) at the end of the list and selects it. Returns why not, if it cannot be.</summary>
public sealed class AddWorldRegion(
    CheckWorldRegionName checkName,
    CheckWorldRegionPlacement checkPlacement,
    AddUsedTileSets addUsedTileSets)
{
    public string? Execute(EditorState state, string name, Rectangle bounds)
    {
        var trimmed = name.Trim();
        var secondary = state.Mode == EditorMode.SecondaryRegions;
        var error = checkName.Execute(state.ActiveRegions, name: trimmed, index: -1)
            ?? checkPlacement.Execute(state.ActiveRegions, bounds, index: -1, allowOverlap: secondary);
        if (error is null)
        {
            state.ActiveRegions.Add(
                new WorldRegion(Name: trimmed, bounds, Layer: secondary ? new SecondaryLayer() : null)
            );
            state.ActiveSelected = state.ActiveRegions.Count - 1;
            addUsedTileSets.Execute(state);
            state.Dirty = true;
        }

        return error;
    }
}
