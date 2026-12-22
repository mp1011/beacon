namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Removes the selected Beacon. Does nothing during a drag, which holds on to it.</summary>
public sealed class DeleteWorldBeacon
{
    public void Execute(EditorState state)
    {
        var index = state.SelectedBeacon;
        if (state.BeaconDrag is not null || index < 0 || index >= state.Beacons.Count)
        {
            return;
        }

        state.LitBeacons.Remove(state.Beacons[index]);
        state.Beacons.RemoveAt(index);
        state.SelectedBeacon = -1;
        state.Dirty = true;
    }
}
