namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>Moves the map by a distance in screen pixels, as if dragged.</summary>
public sealed class PanView
{
    public void Execute(WorldView view, int dx, int dy)
    {
        view.Left -= dx / view.Scale;
        view.Top -= dy / view.Scale;
        view.Fitted = false;
    }
}
