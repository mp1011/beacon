namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Gives the selected Secondary Region new layer settings, as the right panel edits them. Returns why not, if they cannot
/// be used: the Order is never 0 and the parallax is a finite number. Does nothing when no Secondary Region is selected.
/// </summary>
public sealed class SetRegionLayer
{
    public string? Execute(EditorState state, SecondaryLayer layer)
    {
        var index = state.SelectedSecondary;
        if (index < 0 || index >= state.SecondaryRegions.Count)
        {
            return null;
        }

        if (layer.Order == 0)
        {
            return "Order is never 0: negative is behind the Main Layer, positive in front of it.";
        }

        if (!double.IsFinite(layer.ParallaxX) || !double.IsFinite(layer.ParallaxY))
        {
            return "Parallax must be a number.";
        }

        if (state.SecondaryRegions[index].Layer != layer)
        {
            state.SecondaryRegions[index] = state.SecondaryRegions[index] with { Layer = layer };
            state.Dirty = true;
        }

        return null;
    }
}
