namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Adds a Beacon on the tile at the centre of the view.</summary>
public sealed class AddWorldBeacon
{
    public void Execute(EditorState state, WorldView view, Size canvas)
    {
        state.Beacons.Add(new TileCoordinate(
            X: (int)Math.Floor(view.WorldX(canvas.Width / 2.0)),
            Y: (int)Math.Floor(view.WorldY(canvas.Height / 2.0))
        ));
        state.Dirty = true;
    }
}
