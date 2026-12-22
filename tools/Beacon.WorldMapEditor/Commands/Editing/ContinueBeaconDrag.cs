namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Moves the grabbed Beacon by as many tiles as the cursor has moved since it was grabbed. Nothing moves until the cursor
/// has travelled <see cref="ContinueRegionDrag.ClickDistance"/> screen pixels, as a press that travels less is a click.
/// </summary>
public sealed class ContinueBeaconDrag
{
    public void Execute(EditorState state, WorldView view, Point screen)
    {
        if (state.BeaconDrag is not { } drag)
        {
            return;
        }

        var dx = screen.X - drag.StartScreen.X;
        var dy = screen.Y - drag.StartScreen.Y;
        if (!drag.Moved && dx * dx + dy * dy < ContinueRegionDrag.ClickDistance * ContinueRegionDrag.ClickDistance)
        {
            return;
        }

        state.BeaconDrag = drag with { Moved = true };
        var tile = new TileCoordinate(
            X: drag.Start.X + (int)Math.Floor(view.WorldX(screen.X)) - drag.Press.X,
            Y: drag.Start.Y + (int)Math.Floor(view.WorldY(screen.Y)) - drag.Press.Y
        );
        if (state.Beacons[drag.Index] is var old && old != tile)
        {
            // View Light Levels keeps lighting it.
            if (state.LitBeacons.Remove(old))
            {
                state.LitBeacons.Add(tile);
            }

            state.Beacons[drag.Index] = tile;
            state.Dirty = true;
        }
    }
}
