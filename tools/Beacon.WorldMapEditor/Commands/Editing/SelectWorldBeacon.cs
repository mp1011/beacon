namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Selects a Beacon and centres the view on it. An index of no Beacon selects none and leaves the view.</summary>
public sealed class SelectWorldBeacon
{
    public void Execute(EditorState state, WorldView view, Size canvas, int index)
    {
        if (index < 0 || index >= state.Beacons.Count)
        {
            state.SelectedBeacon = -1;
            return;
        }

        state.SelectedBeacon = index;
        view.Left = state.Beacons[index].X + 0.5 - canvas.Width / 2.0 / view.Scale;
        view.Top = state.Beacons[index].Y + 0.5 - canvas.Height / 2.0 / view.Scale;
        view.Fitted = false;
    }
}
