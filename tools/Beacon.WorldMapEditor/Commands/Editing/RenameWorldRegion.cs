namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Renames the selected region, keeping its place. Returns why not, if the name cannot be used.</summary>
public sealed class RenameWorldRegion(CheckWorldRegionName checkName)
{
    public string? Execute(EditorState state, string name)
    {
        var regions = state.ActiveRegions;
        var index = state.ActiveSelected;
        if (index < 0 || index >= regions.Count)
        {
            return null;
        }

        var trimmed = name.Trim();
        var error = checkName.Execute(regions, name: trimmed, index);
        if (error is null && trimmed != regions[index].Name)
        {
            if (state.Mode == EditorMode.SecondaryRegions)
            {
                if (state.DrawTarget == regions[index].Name)
                {
                    state.DrawTarget = trimmed;
                }

                if (state.SecondaryTiles.Remove(key: regions[index].Name, value: out var tiles))
                {
                    state.SecondaryTiles.Add(key: trimmed, value: tiles);
                }

                if (state.SecondaryMasks.Remove(key: regions[index].Name, value: out var mask))
                {
                    state.SecondaryMasks.Add(key: trimmed, value: mask);
                }
            }

            regions[index] = regions[index] with { Name = trimmed };
            state.Dirty = true;
        }

        return error;
    }
}
