namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the level behind the actors: the lit tiles, then the Beacon. Needs an active camera.</summary>
public sealed class DrawLevel(DrawTiles drawTiles, DrawBeacon drawBeacon)
{
    public void Execute()
    {
        drawTiles.Execute();
        drawBeacon.Execute();
    }
}
