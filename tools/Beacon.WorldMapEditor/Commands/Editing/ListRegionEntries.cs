namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The rows of the region list: in Tiles mode the main regions then the Secondary Regions (labelled so that equal names can
/// be told apart), in the other modes the mode's own regions. Never modifies the state.
/// </summary>
public sealed class ListRegionEntries
{
    public const string SecondarySuffix = " (secondary)";

    public RegionList Execute(EditorState state)
    {
        var entries = new List<RegionEntry>();
        IEnumerable<RegionEntry> Entries(List<WorldRegion> regions, bool secondary, string suffix) =>
            regions.Select(
                (region, index) => new RegionEntry(Secondary: secondary, Index: index, Label: region.Name + suffix)
            );

        if (state.Mode == EditorMode.Tiles)
        {
            entries.AddRange(Entries(state.Regions, secondary: false, suffix: ""));
            entries.AddRange(Entries(state.SecondaryRegions, secondary: true, suffix: SecondarySuffix));
        }
        else
        {
            var secondary = state.Mode == EditorMode.SecondaryRegions;
            entries.AddRange(Entries(state.ActiveRegions, secondary, suffix: ""));
        }

        var selected = entries.FindIndex(
            entry => entry.Secondary == state.ActiveIsSecondary && entry.Index == state.ActiveSelected
        );
        return new RegionList(entries, selected);
    }
}
