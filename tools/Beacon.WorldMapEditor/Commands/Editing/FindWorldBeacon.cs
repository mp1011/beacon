namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// The index of the Beacon under a screen point, or -1. The nearest wins, and the one drawn on top of equally near ones.
/// A Beacon is grabbed anywhere on its sprite or tile, and within <see cref="GrabDistance"/> pixels when the tile is
/// smaller. Nearness is to the tile's centre.
/// </summary>
public sealed class FindWorldBeacon(WorldImages images, LocateBeaconArt locateBeaconArt)
{
    public const int GrabDistance = 8;

    public int Execute(EditorState state, WorldView view, Point screen)
    {
        var reach = Math.Max(GrabDistance, view.Scale / 2);
        var found = -1;
        var nearest = double.PositiveInfinity;
        for (var i = 0; i < state.Beacons.Count; i++)
        {
            var x = Math.Abs(view.ScreenX(state.Beacons[i].X + 0.5) - screen.X);
            var y = Math.Abs(view.ScreenY(state.Beacons[i].Y + 0.5) - screen.Y);
            var distance = x * x + y * y;
            var beacon = state.Beacons[i];
            var onSprite = images.BeaconParts.Any(part => locateBeaconArt.Execute(view, beacon, part).Contains(screen));
            if ((onSprite || (x <= reach && y <= reach)) && distance <= nearest)
            {
                found = i;
                nearest = distance;
            }
        }

        return found;
    }
}
