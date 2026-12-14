namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the level behind the actors, back to front: the layers behind, the empty tiles' fill, the Beacon, then the solid
/// tiles. The Beacon is therefore in front of the background but behind every solid tile. Needs an active camera.
/// </summary>
public sealed class DrawLevel(DrawTileLayers drawTileLayers, DrawTiles drawTiles, DrawBeacon drawBeacon)
{
    public void Execute()
    {
        drawTileLayers.Execute(inFront: false);
        drawTiles.Execute(solid: false);
        drawBeacon.Execute();
        drawTiles.Execute(solid: true);
    }
}
