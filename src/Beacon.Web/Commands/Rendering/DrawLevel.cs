namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the level behind the actors: the layers behind, the lit tiles, then the Beacon. Needs an active camera.
/// </summary>
public sealed class DrawLevel(DrawTileLayers drawTileLayers, DrawTiles drawTiles, DrawBeacon drawBeacon)
{
    public void Execute()
    {
        drawTileLayers.Execute(inFront: false);
        drawTiles.Execute();
        drawBeacon.Execute();
    }
}
