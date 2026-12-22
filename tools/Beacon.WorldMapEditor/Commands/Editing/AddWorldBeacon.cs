namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Adds a Beacon on the tile at the centre of the view.</summary>
public sealed class AddWorldBeacon
{
    public void Execute(EditorState state, WorldView view, Size canvas)
    {
        state.Beacons.Add(view.CenterTile(canvas));
        state.Dirty = true;
    }
}
