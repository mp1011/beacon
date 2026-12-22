namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// In Object Placement mode, centres the view on the selected region, so that an enemy added next lands in it. Leaves the
/// view as it is in the other modes and with no region selected.
/// </summary>
public sealed class CenterViewOnRegion
{
    public void Execute(EditorState state, WorldView view, Size canvas)
    {
        if (state.Mode != EditorMode.ObjectPlacement || state.ActiveRegion is not { Bounds: var bounds })
        {
            return;
        }

        view.Left = bounds.X + (bounds.Width - canvas.Width / view.Scale) / 2;
        view.Top = bounds.Y + (bounds.Height - canvas.Height / view.Scale) / 2;
        view.Fitted = false;
    }
}
