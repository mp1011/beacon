namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Checks or unchecks a Beacon, by its index, for View Light Levels mode (see <see cref="EditorState.LitBeacons"/>). A view
/// setting: never marks the document unsaved. An index out of range does nothing.
/// </summary>
public sealed class SetBeaconLit
{
    public void Execute(EditorState state, int index, bool lit)
    {
        if (index < 0 || index >= state.Beacons.Count)
        {
            return;
        }

        if (lit)
        {
            state.LitBeacons.Add(state.Beacons[index]);
        }
        else
        {
            state.LitBeacons.Remove(state.Beacons[index]);
        }
    }
}
