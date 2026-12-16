namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Grabs the Beacon under the left button going down. Returns false, changing nothing, when there is none.</summary>
public sealed class BeginBeaconDrag(FindWorldBeacon findWorldBeacon)
{
    public bool Execute(EditorState state, WorldView view, Point screen)
    {
        var index = findWorldBeacon.Execute(state, view, screen);
        if (index < 0)
        {
            return false;
        }

        state.BeaconDrag = new BeaconDrag(
            index,
            Start: state.Beacons[index],
            Press: new TileCoordinate(
                X: (int)Math.Floor(view.WorldX(screen.X)),
                Y: (int)Math.Floor(view.WorldY(screen.Y))
            ),
            StartScreen: screen
        );
        return true;
    }
}
